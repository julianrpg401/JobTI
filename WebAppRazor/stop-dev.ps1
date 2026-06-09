# Script para detener todos los procesos de desarrollo

Write-Host "Deteniendo todos los procesos de desarrollo..." -ForegroundColor Yellow

# Detener jobs de PowerShell
Get-Job | Stop-Job -ErrorAction SilentlyContinue
Get-Job | Remove-Job -ErrorAction SilentlyContinue

# Detener procesos de dotnet watch
Get-Process -Name dotnet -ErrorAction SilentlyContinue | Where-Object {
    $_.CommandLine -like "*watch*" -or $_.CommandLine -like "*WebAppRazor*"
} | Stop-Process -Force -ErrorAction SilentlyContinue

# Detener procesos de node (Tailwind)
Get-Process -Name node -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue

# Liberar puertos
$ports = @(5187, 5188, 7155, 7156)
foreach ($port in $ports) {
    $connection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($connection) {
        $processId = $connection.OwningProcess | Select-Object -First 1
        Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
        Write-Host "Puerto $port liberado" -ForegroundColor Green
    }
}

Write-Host "`nTodos los procesos detenidos correctamente!" -ForegroundColor Green
