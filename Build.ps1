param(
    [string]$ManagedDir = "${env:ProgramFiles(x86)}\Steam\steamapps\common\REPO\REPO_Data\Managed",
    [string]$BepCore = "$env:APPDATA\com.kesomannen.gale\repo\profiles\Default\BepInEx\core",
    [switch]$Offline
)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $options = @()
    if ($Offline) { $options = @("-p:RestoreSources=$env:USERPROFILE\.nuget\packages", '-p:NuGetAudit=false') }
    dotnet build LobbyNotifier.sln -c Release "-p:ManagedDir=$ManagedDir" "-p:BepCore=$BepCore" @options
    if ($LASTEXITCODE) { throw 'Release build failed.' }
    dotnet run --project Tests\Tests.csproj -c Release @options
    if ($LASTEXITCODE) { throw 'Tests failed.' }
    $dll = (Resolve-Path 'LobbyNotifier\bin\Release\netstandard2.1\LobbyNotifier.dll').Path
    $metadata = Get-Content manifest.json -Raw | ConvertFrom-Json
    $version = [Reflection.AssemblyName]::GetAssemblyName($dll).Version.ToString(3)
    $info = Get-Content LobbyNotifier\PluginInfo.cs -Raw
    if ($metadata.name -cne 'LobbyNotifier' -or $metadata.version_number -ne $version -or
        !$info.Contains(('Version = "{0}"' -f $version))) { throw 'Check plugin and manifest versions.' }
    if (!(Test-Path -LiteralPath icon.png -PathType Leaf)) {
        Write-Output "DLL ready. Add icon.png beside Build.bat and rebuild to create a ZIP."
        return
    }
    Add-Type -AssemblyName System.Drawing
    $img = [Drawing.Image]::FromFile((Resolve-Path icon.png).Path)
    try {
        if ($img.Width -ne 256 -or $img.Height -ne 256 -or $img.RawFormat.Guid -ne [Drawing.Imaging.ImageFormat]::Png.Guid) {
            throw 'Expected a 256x256 PNG icon.'
        }
    }
    finally { $img.Dispose() }
    New-Item -ItemType Directory -Path Thunderstore -Force | Out-Null
    $zip = "Thunderstore\LobbyNotifier-$version.zip"
    $files = @($dll, 'manifest.json', 'README.md', 'CHANGELOG.md', 'icon.png')
    Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::OpenRead((Resolve-Path $zip).Path)
    try {
        if ($archive.Entries.Count -ne $files.Count) { throw 'Unexpected package contents.' }
        foreach ($file in $files) {
            $entry = $archive.GetEntry([IO.Path]::GetFileName($file))
            if (!$entry -or $entry.Length -ne (Get-Item $file).Length) { throw "Invalid entry $file" }
        }
    }
    finally { $archive.Dispose() }
    Write-Output "Built $zip"
}
finally { Pop-Location }
