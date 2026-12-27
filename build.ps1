$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$source = Join-Path $root 'src'
$dist = Join-Path $root 'dist'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) {
    throw 'The Windows .NET Framework C# compiler is required.'
}

$units = @(
    'Launcher.cs', 'GameLanguage.cs', 'Interface.cs', 'BindingConflicts.cs',
    'BindingGrid.cs', 'PauseBinding.cs', 'CameraPan.cs', 'PauseIndicator.cs',
    'PauseLayout.cs', 'TacticalPause.cs', 'CompanionPanel.cs'
) | ForEach-Object { Join-Path $source $_ }
$readme = Join-Path $root 'README.txt'
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$temp = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString())
New-Item -ItemType Directory -Path $temp | Out-Null

try {
    # Keep the original internal assembly name.
    $binary = Join-Path $temp 'Integrated.exe'
    & $compiler /nologo /target:winexe /platform:x64 "/out:$binary" `
        "/win32icon:$source\radar.ico" "/win32manifest:$source\dpi.manifest" `
        "/resource:$readme,PlayerGuide" @units
    if ($LASTEXITCODE -ne 0) { throw 'Launcher compilation failed.' }

    $assembly = [Reflection.Assembly]::ReflectionOnlyLoad([IO.File]::ReadAllBytes($binary))
    $machine = [Reflection.ImageFileMachine]::I386
    $kind = [Reflection.PortableExecutableKinds]::NotAPortableExecutableImage
    $assembly.ManifestModule.GetPEKind([ref]$kind, [ref]$machine)
    if ($machine -ne [Reflection.ImageFileMachine]::AMD64 -or
        $assembly.GetManifestResourceNames() -cnotcontains 'PlayerGuide') {
        throw 'Expected an x64 launcher with an embedded player guide.'
    }

    Copy-Item -LiteralPath $binary -Destination (Join-Path $dist 'C&C-Generals-CmdPause.exe') -Force
    Copy-Item -LiteralPath $readme, "$root\LICENSE", "$root\CHANGELOG.txt" -Destination $dist -Force
} finally {
    Remove-Item -LiteralPath $temp -Recurse -Force
}
