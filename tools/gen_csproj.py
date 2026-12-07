import os, glob
# Regenerates the old-style (VS2017) .csproj and packages.config files: every *.cs under each project folder is compiled.
# Usage: python tools/gen_csproj.py

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)

GUIDS = {
    'Plot3D': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E01}',
    'Plot3D.WinForms': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E02}',
    'Plot3D.Demo': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E03}',
    'Plot3D.Skia': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E04}',
    'Plot3D.RenderTests': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E05}',
    'Plot3D.Examples': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E06}',
    'Plot3D.OpenGL': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E07}',
    'Plot3D.GLTests': '{6B1E2A4C-1F0A-4C3E-9B0E-1A2B3C4D5E08}',
}

def ref(name, version, path):
    return (f'    <Reference Include="{name}">\n'
            f'      <HintPath>..\\..\\packages\\{path}</HintPath>\n'
            f'    </Reference>')

OPENTK = ref('OpenTK', '3.3.3', 'OpenTK.3.3.3\\lib\\net20\\OpenTK.dll')
GLCONTROL = ref('OpenTK.GLControl', '3.3.3', 'OpenTK.GLControl.3.3.3\\lib\\net20\\OpenTK.GLControl.dll')
SKIA = '\n'.join([
    # SkiaSharp 2.88 ships lib\net462 at the lowest for .NET Framework, so a net461 project uses its netstandard2.0 build
    ref('SkiaSharp', '2.88.9', 'SkiaSharp.2.88.9\\lib\\netstandard2.0\\SkiaSharp.dll'),
    ref('System.Memory', '4.5.5', 'System.Memory.4.5.5\\lib\\net461\\System.Memory.dll'),
    ref('System.Buffers', '4.5.1', 'System.Buffers.4.5.1\\lib\\net461\\System.Buffers.dll'),
    ref('System.Numerics.Vectors', '4.5.0', 'System.Numerics.Vectors.4.5.0\\lib\\net46\\System.Numerics.Vectors.dll'),
    ref('System.Runtime.CompilerServices.Unsafe', '4.5.3', 'System.Runtime.CompilerServices.Unsafe.4.5.3\\lib\\net461\\System.Runtime.CompilerServices.Unsafe.dll'),
    # A netstandard2.0 assembly needs netstandard.dll. MSBuild's .NET Standard extension adds it (and copies the
    # runtime facades) when DependsOnNETStandard is true; MSBuild installs without that extension (some VS2017
    # setups) get an explicit compile-time reference instead. .NET Framework 4.7.1+ runtimes have netstandard.dll.
    '    <Reference Include="netstandard" Condition="!Exists(\'$(MSBuildExtensionsPath)\\Microsoft\\Microsoft.NET.Build.Extensions\\Microsoft.NET.Build.Extensions.NETFramework.targets\')">\n'
    '      <HintPath>..\\..\\packages\\NETStandard.Library.2.0.3\\build\\netstandard2.0\\ref\\netstandard.dll</HintPath>\n'
    '      <Private>False</Private>\n'
    '    </Reference>',
])

# The netstandard2.0 SkiaSharp.dll looks for libSkiaSharp.dll next to the executable, not in the x86\ / x64\
# folders the NativeAssets targets use for .NET Framework. Plot3D.Skia copies the native libraries into
# x86\, x64\ and arm64\ itself (these items flow to every project that references Plot3D.Skia) and
# NativeSkia.cs loads the right one before SkiaSharp's first call.
SKIA_NATIVE = '  <ItemGroup>\n' + ''.join(
    f'    <None Include="..\\..\\packages\\SkiaSharp.NativeAssets.Win32.2.88.9\\runtimes\\win-{a}\\native\\libSkiaSharp.dll">\n'
    f'      <Link>{a}\\libSkiaSharp.dll</Link>\n'
    '      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>\n'
    '      <Visible>false</Visible>\n'
    '    </None>\n'
    for a in ['x86', 'x64', 'arm64']) + '  </ItemGroup>'

PK_OPENTK = '  <package id="OpenTK" version="3.3.3" targetFramework="net461" />'
PK_GLCONTROL = '  <package id="OpenTK.GLControl" version="3.3.3" targetFramework="net461" />'
PK_SKIA = '\n'.join([
    '  <package id="SkiaSharp" version="2.88.9" targetFramework="net461" />',
    '  <package id="SkiaSharp.NativeAssets.Win32" version="2.88.9" targetFramework="net461" />',
    '  <package id="NETStandard.Library" version="2.0.3" targetFramework="net461" />',
    '  <package id="Microsoft.NETCore.Platforms" version="1.1.0" targetFramework="net461" />',
    '  <package id="System.Buffers" version="4.5.1" targetFramework="net461" />',
    '  <package id="System.Memory" version="4.5.5" targetFramework="net461" />',
    '  <package id="System.Numerics.Vectors" version="4.5.0" targetFramework="net461" />',
    '  <package id="System.Runtime.CompilerServices.Unsafe" version="4.5.3" targetFramework="net461" />',
])


def csproj(name, folder, output, refs, sysrefs, projrefs, imports='', items='', netstandard=False):
    files = sorted(os.path.relpath(p, folder).replace('/', '\\')
                   for p in glob.glob(folder + '/**/*.cs', recursive=True))
    compile_items = '\n'.join(f'    <Compile Include="{f}" />' for f in files)
    sys_items = '\n'.join(f'    <Reference Include="{r}" />' for r in sysrefs)
    proj_items = '\n'.join(
        f'    <ProjectReference Include="{path}">\n      <Project>{GUIDS[n]}</Project>\n      <Name>{n}</Name>\n    </ProjectReference>'
        for n, path in projrefs)
    extra = '    <DependsOnNETStandard>true</DependsOnNETStandard>\n' if netstandard else ''
    if output in ('WinExe', 'Exe'):
        extra += (f'    <StartupObject>{name}.Program</StartupObject>\n'
                 '    <AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>\n')
    text = f'''<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" DefaultTargets="Build" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <Import Project="$(MSBuildExtensionsPath)\\$(MSBuildToolsVersion)\\Microsoft.Common.props" Condition="Exists('$(MSBuildExtensionsPath)\\$(MSBuildToolsVersion)\\Microsoft.Common.props')" />
  <PropertyGroup>
    <Configuration Condition=" '$(Configuration)' == '' ">Debug</Configuration>
    <Platform Condition=" '$(Platform)' == '' ">AnyCPU</Platform>
    <ProjectGuid>{GUIDS[name]}</ProjectGuid>
    <OutputType>{output}</OutputType>
    <RootNamespace>{name}</RootNamespace>
    <AssemblyName>{name}</AssemblyName>
    <TargetFrameworkVersion>v4.6.1</TargetFrameworkVersion>
    <FileAlignment>512</FileAlignment>
    <LangVersion>7.3</LangVersion>
    <Deterministic>true</Deterministic>
{extra}  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
    <DebugSymbols>true</DebugSymbols>
    <DebugType>full</DebugType>
    <Optimize>false</Optimize>
    <OutputPath>bin\\Debug\\</OutputPath>
    <DefineConstants>DEBUG;TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <PlatformTarget>AnyCPU</PlatformTarget>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
    <DebugType>pdbonly</DebugType>
    <Optimize>true</Optimize>
    <OutputPath>bin\\Release\\</OutputPath>
    <DefineConstants>TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <PlatformTarget>AnyCPU</PlatformTarget>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <ItemGroup>
{refs}
{sys_items}
  </ItemGroup>
  <ItemGroup>
{compile_items}
  </ItemGroup>
  <ItemGroup>
    <None Include="packages.config" />
  </ItemGroup>
'''
    resources = sorted(os.path.relpath(p, folder).replace('/', '\\') for p in glob.glob(folder + '/*.bin') + glob.glob(folder + '/*.ttf'))
    if resources:
        text += '  <ItemGroup>\n' + ''.join(
            f'    <EmbeddedResource Include="{r}">\n      <LogicalName>{name}.{r}</LogicalName>\n    </EmbeddedResource>\n'
            for r in resources) + '  </ItemGroup>\n'
    if items:
        text += items + '\n'
    if projrefs:
        text += f'  <ItemGroup>\n{proj_items}\n  </ItemGroup>\n'
    text += '  <Import Project="$(MSBuildToolsPath)\\Microsoft.CSharp.targets" />\n'
    if imports:
        text += imports + '\n'
    text += '</Project>\n'
    open(f'{folder}/{name}.csproj', 'w').write(text)


def packages(folder, *entries):
    body = '\n'.join(entries)
    open(f'{folder}/packages.config', 'w').write(
        f'<?xml version="1.0" encoding="utf-8"?>\n<packages>\n{body}\n</packages>\n')


core_sys = ['System', 'System.Core', 'System.Drawing', 'System.Numerics', 'System.Xml', 'System.Xml.Linq']
# the core must not use System.Drawing (it also builds as netstandard2.0)
csproj('Plot3D', 'src/Plot3D', 'Library', '', ['System', 'System.Core', 'System.Numerics', 'System.Xml', 'System.Xml.Linq'], [])
packages('src/Plot3D')

# own GL bindings (Gl.cs) and an embedded font atlas (FontAtlas.bin): no OpenTK, no System.Drawing
csproj('Plot3D.OpenGL', 'src/Plot3D.OpenGL', 'Library', '', ['System', 'System.Core', 'System.Numerics', 'System.Xml', 'System.Xml.Linq'],
       [('Plot3D', '..\\Plot3D\\Plot3D.csproj')])
packages('src/Plot3D.OpenGL')

csproj('Plot3D.WinForms', 'src/Plot3D.WinForms', 'Library', OPENTK + '\n' + GLCONTROL,
       core_sys + ['System.Windows.Forms'], [('Plot3D', '..\\Plot3D\\Plot3D.csproj'),
                                             ('Plot3D.OpenGL', '..\\Plot3D.OpenGL\\Plot3D.OpenGL.csproj')])
packages('src/Plot3D.WinForms', PK_OPENTK, PK_GLCONTROL)

csproj('Plot3D.Skia', 'src/Plot3D.Skia', 'Library', SKIA, core_sys,
       [('Plot3D', '..\\Plot3D\\Plot3D.csproj')], items=SKIA_NATIVE, netstandard=True)
packages('src/Plot3D.Skia', PK_SKIA)

csproj('Plot3D.Examples', 'examples/Plot3D.Examples', 'Library', '', core_sys,
       [('Plot3D', '..\\..\\src\\Plot3D\\Plot3D.csproj')])
packages('examples/Plot3D.Examples')

csproj('Plot3D.Demo', 'demo/Plot3D.Demo', 'WinExe', OPENTK + '\n' + GLCONTROL + '\n' + SKIA,
       core_sys + ['System.Windows.Forms'],
       [('Plot3D', '..\\..\\src\\Plot3D\\Plot3D.csproj'),
        ('Plot3D.WinForms', '..\\..\\src\\Plot3D.WinForms\\Plot3D.WinForms.csproj'),
        ('Plot3D.OpenGL', '..\\..\\src\\Plot3D.OpenGL\\Plot3D.OpenGL.csproj'),
        ('Plot3D.Skia', '..\\..\\src\\Plot3D.Skia\\Plot3D.Skia.csproj'),
        ('Plot3D.Examples', '..\\..\\examples\\Plot3D.Examples\\Plot3D.Examples.csproj')],
       netstandard=True)
packages('demo/Plot3D.Demo', PK_OPENTK, PK_GLCONTROL, PK_SKIA)
csproj('Plot3D.RenderTests', 'tests/Plot3D.RenderTests', 'Exe', SKIA, core_sys,
       [('Plot3D', '..\\..\\src\\Plot3D\\Plot3D.csproj'),
        ('Plot3D.Skia', '..\\..\\src\\Plot3D.Skia\\Plot3D.Skia.csproj'),
        ('Plot3D.Examples', '..\\..\\examples\\Plot3D.Examples\\Plot3D.Examples.csproj')],
       netstandard=True)
packages('tests/Plot3D.RenderTests', PK_SKIA)
csproj('Plot3D.GLTests', 'tests/Plot3D.GLTests', 'Exe', '', core_sys,
       [('Plot3D', '..\\..\\src\\Plot3D\\Plot3D.csproj'),
        ('Plot3D.OpenGL', '..\\..\\src\\Plot3D.OpenGL\\Plot3D.OpenGL.csproj'),
        ('Plot3D.Examples', '..\\..\\examples\\Plot3D.Examples\\Plot3D.Examples.csproj')])
packages('tests/Plot3D.GLTests')
print('ok')
