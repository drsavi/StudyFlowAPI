# Remove o banco SQLite local e recria com a migration existente.
# Uso: .\scripts\reset-db.ps1 (a partir da pasta StudyFlow.Api)

$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $PSScriptRoot
$dbFile = Join-Path $projectRoot "studyflow.db"
$dbWal = "$dbFile-wal"
$dbShm = "$dbFile-shm"

Write-Host "Resetando banco SQLite..."

foreach ($file in @($dbFile, $dbWal, $dbShm)) {
    if (Test-Path $file) {
        Remove-Item $file -Force
        Write-Host "  Removido: $file"
    }
}

Push-Location $projectRoot
try {
    dotnet ef database update
    Write-Host "Banco recriado com sucesso."
}
finally {
    Pop-Location
}
