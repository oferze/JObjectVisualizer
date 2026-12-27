# Builds the visualizer and copies it to the visualizers folder of every Visual Studio version
# from 2026 onwards that the current user has. Run it again after installing a newer version.
param(
    # The folder that contains the "Visual Studio <version>" folders.
    [string]$DocumentsPath = [Environment]::GetFolderPath('MyDocuments')
)

$ErrorActionPreference = 'Stop'

# Visual Studio 2026 names its folder by version ("Visual Studio 18"), earlier ones by year
# ("Visual Studio 2022"). Accept both styles, in case a later version goes back to years.
$folders = @(Get-ChildItem $DocumentsPath -Directory -Filter 'Visual Studio *' | Where-Object {
    $_.Name -match '^Visual Studio (\d+)$' -and
    (([int]$Matches[1] -ge 18 -and [int]$Matches[1] -lt 100) -or [int]$Matches[1] -ge 2026)
})
if ($folders.Count -eq 0) {
    throw "No Visual Studio 2026 or later folder found in $DocumentsPath. Start Visual Studio once, then run this again."
}

dotnet build "$PSScriptRoot\src\JObjectVisualizer\JObjectVisualizer.csproj" -c Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

$out = "$PSScriptRoot\src\JObjectVisualizer\bin\Release\net472"
foreach ($folder in $folders) {
    $target = Join-Path $folder.FullName 'Visualizers'
    New-Item -ItemType Directory -Force "$target\netstandard2.0" | Out-Null

    # Visual Studio needs both DLLs; the debugged process only loads the one in netstandard2.0.
    Copy-Item "$out\JObjectVisualizer.dll", "$out\JObjectVisualizer.DebuggeeSide.dll" $target -Force
    Copy-Item "$out\JObjectVisualizer.DebuggeeSide.dll" "$target\netstandard2.0" -Force
    Write-Host "Installed to $target"
}

Write-Host 'Restart any running debugging session.'
