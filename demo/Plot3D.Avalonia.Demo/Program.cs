using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Themes.Fluent;
using Plot3D.Avalonia;
using Plot3D.Examples;

namespace Plot3D.AvaloniaDemo
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
        }
    }

    public class App : Application
    {
        public override void Initialize() { Styles.Add(new FluentTheme()); }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }

    /// <summary>Recipe list on the left, the plot on the right, the active renderer at the bottom.</summary>
    public class MainWindow : Window
    {
        public MainWindow()
        {
            Title = "Plot3D — Avalonia";
            Width = 1200;
            Height = 800;

            var plot = new AvaPlot3D();
            var status = new TextBlock { Margin = new Thickness(8, 4), FontSize = 12 };
            var list = new ListBox
            {
                ItemsSource = Cookbook.All.Select(r => r.Category.Title + " · " + r.Title).ToList(),
                Width = 320,
            };
            list.SelectionChanged += (s, e) =>
            {
                if (list.SelectedIndex < 0) return;
                plot.Reset(Cookbook.All[list.SelectedIndex].CreatePlot());
                Plot3D.Examples.Recipes.RecipeInteractions.Apply(plot.Plot, plot.UserInputProcessor);   // recipes that drag data
            };
            plot.ActiveRendererChanged += (s, e) =>
                status.Text = "Renderer: " + plot.ActiveRenderer + (plot.LastFallbackReason != null ? "  (fallback: " + plot.LastFallbackReason + ")" : "")
                              + "   ·   right drag: rotate, middle drag: pan, wheel: zoom";

            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), RowDefinitions = new RowDefinitions("*,Auto") };
            Grid.SetColumn(list, 0);
            Grid.SetColumn(plot, 1);
            Grid.SetRow(status, 1);
            Grid.SetColumnSpan(status, 2);
            grid.Children.Add(list);
            grid.Children.Add(plot);
            grid.Children.Add(status);
            Content = grid;
            list.SelectedIndex = 0;
        }
    }
}
