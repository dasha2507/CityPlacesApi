# Removes build artefacts and IDE caches so the project folder stays small.
# Run before packing the repository into a zip:
#   powershell -ExecutionPolicy Bypass -File .\clean.ps1
# Nothing in the source tree is touched, so the project still builds after
# `dotnet restore` / `dotnet build`.

$root = Split-Path -Parent $MyInvocation.MyCommand.Path

$targets = Get-ChildItem -Path $root -Recurse -Directory -Force -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -in @('bin', 'obj', '.vs', 'TestResults', 'uploads') } |
    Sort-Object { $_.FullName.Length } -Descending

foreach ($dir in $targets) {
    if (Test-Path -LiteralPath $dir.FullName) {
        Remove-Item -LiteralPath $dir.FullName -Recurse -Force -ErrorAction SilentlyContinue
    }
}

$size = (Get-ChildItem -Path $root -Recurse -File -Force -ErrorAction SilentlyContinue |
    Measure-Object Length -Sum).Sum

Write-Host ("Cleaned. Folder size: {0:N2} MB" -f ($size / 1MB))
