# Builds the visualizer and copies it to the current user's Visual Studio 2026 visualizers folder.
$ErrorActionPreference = 'Stop'

dotnet build "$PSScriptRoot\src\JObjectVisualizer\JObjectVisualizer.csproj" -c Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

$out = "$PSScriptRoot\src\JObjectVisualizer\bin\Release\net472"
$target = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Visual Studio 18\Visualizers'
New-Item -ItemType Directory -Force "$target\netstandard2.0" | Out-Null

# Visual Studio needs both DLLs; the debugged process only loads the one in netstandard2.0.
Copy-Item "$out\JObjectVisualizer.dll", "$out\JObjectVisualizer.DebuggeeSide.dll" $target -Force
Copy-Item "$out\JObjectVisualizer.DebuggeeSide.dll" "$target\netstandard2.0" -Force

Write-Host "Installed to $target. Restart any running debugging session."
