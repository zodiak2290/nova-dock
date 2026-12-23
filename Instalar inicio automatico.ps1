$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'NovaDock'
$publish = Join-Path $PSScriptRoot 'publish'
$exe = Join-Path $publish 'NovaDock.exe'

# Evita registrar un acceso directo si la compilacion falla.
if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $publish
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $exe)) {
    throw "La compilacion fallo. Verifica que tengas instalado el SDK de .NET 7 o superior."
}

$shell = New-Object -ComObject WScript.Shell
$startup = [Environment]::GetFolderPath('Startup')
$link = $shell.CreateShortcut((Join-Path $startup 'NovaDock.lnk'))
$link.TargetPath = $exe
$link.WorkingDirectory = $publish
$link.Save()

Write-Host "NovaDock instalado correctamente y configurado para iniciar con Windows." -ForegroundColor Green
Start-Process -FilePath $exe
