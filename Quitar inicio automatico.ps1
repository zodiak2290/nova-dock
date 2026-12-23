$startup = [Environment]::GetFolderPath('Startup')
$link = Join-Path $startup 'NovaDock.lnk'
if (Test-Path $link) {
    Remove-Item $link
    Write-Host 'Inicio automatico desactivado.' -ForegroundColor Green
}
else {
    Write-Host 'NovaDock no estaba configurado para iniciar con Windows.'
}
