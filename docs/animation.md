**[Home](README.md)** · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Interaction](interaction.md) · **Animation** · [Rendering & export](rendering.md)

# Animation and the video player

An animation is a timeline that sets the plot at any instant: the camera, the `Transform` of bodies, any value through a
setter, and free code per frame. Everything is a function of time, so the player can jump anywhere (seek, loop, scrub)
and exports render exact frames at a fixed rate. In WinForms, `PlayerPlot3D` shows it with a control bar like
YouTube's, and you can still pan, rotate and zoom while it plays.

<img src="images/cookbook/transform-player.png" width="600" alt="Animation player">

## Building an animation

```csharp
using Plot3D.Animations;

var aircraft = new Transform3D();
foreach (var part in AddAircraftParts(plot)) part.Transform = aircraft;   // your plottables

var animation = new Animation { Duration = 20 };                          // seconds (0: up to the last keyframe)

animation.Transform(aircraft)                                             // translation, slerped rotation, scale
    .Add(0,  TransformPose.FromEuler(new Coordinates3D(0, 0, 0), 0, 0, 0))
    .Add(10, TransformPose.FromEuler(new Coordinates3D(5, 5, 2), -30, -8, 90))
    .Add(20, TransformPose.FromEuler(new Coordinates3D(0, 10, 4), 0, -8, 180), Easing.Linear);

animation.Camera                                                          // azimuth, elevation, zoom
    .Add(0, new CameraPose(-60, 25))
    .Add(20, new CameraPose(40, 20, 1.3));

animation.Value((p, v) => surface.Opacity = (float)v).Add(0, 1).Add(5, 0.4);   // any number
animation.OnFrame((p, t) => UpdateMyData(t));                                  // free code per frame, after the tracks
animation.Marker(5, "Turn").Marker(14, "Climb");                               // chapters on the progress bar
```

- **Keyframes** may be added in any order. Before the first one the first value holds, after the last the last.
  `Easing.EaseInOut` (the default) starts and ends each segment slowly, `Linear` keeps a constant speed, `Step` jumps.
- **Rotations** are interpolated along the shortest arc (slerp): no gimbal lock, no jump from 359° to 0°. A series
  sampled from a simulation (time, position, attitude) goes in as one keyframe per sample with `Easing.Linear`.
- **The camera** is optional. Without camera keyframes the user keeps full control of the view. With them, the player
  adds the user's own rotation and zoom on top, so the scene can be turned while the animation flies the camera.
  `player.ResetCameraOffset()` (or a double click) returns to the animation's view.

## WinForms: PlayerPlot3D

```csharp
var player = new PlayerPlot3D { Dock = DockStyle.Fill };
form.Controls.Add(player);

// after the form is shown (the OpenGL context exists):
Animation animation = BuildScene(player.Plot);   // add plottables to player.Plot, return the animation
player.Load(animation);
player.Play();
```

`PlayerPlot3D` is a `UserControl` with a `ControlPlot3D` inside (`PlotControl`). `Load` adds the control bar to
`plot.Overlays` (the screen layer over the scene, untouched when you clear or replace plottables), puts its mouse and keyboard handling first in the `UserInputProcessor`, and starts a 15 ms clock that redraws
only when something changed.

| Control | Action |
|---|---|
| Progress bar | click or drag to scrub; markers show as gaps, with their name in the tooltip |
| ▶ / ❚❚, click on the scene | play or pause |
| ⏪ ⏩ | back or forward 5 s |
| ⟲ | loop |
| 1x | speed: 0.25, 0.5, 1, 1.5, 2 |
| ⬇ | export to MP4, GIF or MOV |
| ⛶ | fullscreen (Escape leaves) |
| Double click on the scene | camera back to the animation's view |
| Right drag, middle drag, wheel | rotate, pan, zoom, as always |

Keys: Space or K play/pause, J/L ±10 s, Left/Right ±5 s, comma/period one frame back/forward, Home/End, 0–9 jump to
0–90%, F fullscreen. These keys go to the player first, so the view-preset keys 0–3, F and Home do not also fire.

While playing, the bar hides after 2.5 s without mouse movement (`Overlay.AutoHideSeconds`) and returns when the mouse
moves; while paused it stays. `Overlay.AccentColor`, `Overlay.Speeds`, `ShowExport` and `ShowFullscreen` adjust it,
and `PlayerInputResponse.ClickToTogglePlay = false` frees the left click for selection or dragging data.

## Settings menu

Like YouTube's gear: `ShowSettings = true` adds the button, and `SettingsMenu` lists what it opens.

<img src="images/cookbook/transform-player-menu.png" width="600" alt="Player settings menu">

```csharp
var overlay = player.Overlay;
overlay.ShowSettings = true;
overlay.ShowSpeed = false;   // speed and loop move from the bar into the menu
overlay.ShowLoop = false;

overlay.SettingsMenu.Add(PlayerMenuItems.Speed(overlay, new double[] { 0.5, 1, 2, 4, 8, 16 }));
overlay.SettingsMenu.Add(PlayerMenuItems.Loop(player.Player));
overlay.SettingsMenu.Add(new MenuToggle("Show trajectory", () => path.IsVisible, v => path.IsVisible = v));
overlay.SettingsMenu.Add(new MenuChoice("Colormap", new[] { "Viridis", "Turbo", "Jet" }, 0,
    i => surface.Colormap = maps[i]));
overlay.SettingsMenu.Add(new MenuSubmenu("Camera", new PlayerMenuItem[] { /* more rows */ }));
overlay.SettingsMenu.Add(new MenuSeparator());
overlay.SettingsMenu.Add(PlayerMenuItems.Export(overlay, "Export video…"));
overlay.SettingsMenu.Add(new MenuAction("Reset camera", player.Player.ResetCameraOffset) { IsEnabled = false });
```

| Row | Shows | A click |
|---|---|---|
| `MenuAction` | a label | runs the action and closes the menu (`CloseMenu = false` keeps it open) |
| `MenuToggle` | a label and a switch | flips the value |
| `MenuChoice` | a label, the current option and › | opens a page listing the options with a ✓; picking one returns |
| `MenuSubmenu` | a label, an optional `Summary` and › | opens a page with its `Items` |
| `MenuSeparator` | a thin line | — |

Every row has `IsEnabled` (greyed out and not clickable) and `IsVisible`. Toggles and choices read their value with a
function each time the menu draws, so they always show the current state. `MenuChoice` can also keep its own
selection (`new MenuChoice(text, options, selected, onChange)`).

The menu opens above the gear and stays inside the control (taller menus scroll with the wheel). A click outside closes
it without reaching the scene; Escape or ← goes back a page or closes it; ↑ ↓ and Enter work the rows. The bar stays
visible while it is open, and the menu is never in exported videos. `OpenSettings()` and `CloseSettings()` open and
close it from code.

## Exporting

The export button asks for a file. From code:

```csharp
player.ExportWidth = 1280;                 // 0: the control's size
player.ExportHeight = 720;
player.FfmpegPath = @"C:\tools\ffmpeg.exe"; // only for MOV/WebM (MP4 uses Windows' own encoder)
player.ExportCompleted += (s, e) => MessageBox.Show(e.Error == null ? "Done" : e.Error.Message);
player.Export("flight.mp4", fps: 30);   // at the player's speed
```

Frames are rendered offscreen with the control's OpenGL context at the requested size, without the control bar,
whatever the speed of the machine. The export uses the speed selected in the player: at 4x, a 20 s animation becomes a
5 s file with a quarter of the frames (`ExportAtPlaybackSpeed = false` always exports in real time). GIFs default to 15
fps (`GifFrameRate`), videos to the player's `FrameRate` (30); `Export(path, fps)` overrides both. The export runs in steps on the UI thread and the bar shows the
progress. The camera is the animation's plus the user's offset at the moment of the export.

| Format | How | Notes |
|---|---|---|
| `.mp4` on Windows | H.264 through Media Foundation, built into Windows | nothing to install; small and sharp |
| `.mp4` elsewhere, `.mov`, `.mkv` | H.264 through ffmpeg | needs ffmpeg |
| `.webm` | VP9 through ffmpeg | for the web |
| `.gif` | written by Plot3D | no dependencies; 252 colors with ordered dithering, larger files |

`VideoEncoder` chooses who writes MP4: `Auto` (default) uses Media Foundation on Windows unless `FfmpegPath` is set,
and falls back to ffmpeg if Media Foundation cannot start (Windows "N" editions without the Media Feature Pack, Windows
Server without its Media Foundation feature). `MediaFoundation` and `Ffmpeg` force one.

## Without WinForms

The pieces are in the core library and work with any host:

- `AnimationPlayer`: the clock (`Play`, `Pause`, `Seek`, `StepFrame`, `Speed`, `Loop`). Call `Update()` every
  frame and redraw when it returns true. `ApplyAt(t)` sets the plot at any time without moving the player.
- `PlayerOverlay`: the control bar, drawn in screen pixels. Add it to `plot.Overlays`, the screen layer drawn over
  everything and kept apart from your plottables (clearing them does not remove it). `NeedsRedraw()` tells the host when the bar
  appears, hides or animates.
- `PlayerInputResponse`: insert it at index 0 of `UserInputProcessor.UserActionResponses`.
- `VideoWriter.Create(path, width, height, fps)`: `AddFrame(rgba)` for each frame, then `Dispose`
  (`GifWriter`, `MediaFoundationWriter` and `FfmpegWriter` can also be created directly). Frames come from
  `ControlPlot3D.CaptureFrame(w, h)`, `GlFrameCapture` with any OpenGL context, or a Skia render (see
  [Headless](headless.md)).
