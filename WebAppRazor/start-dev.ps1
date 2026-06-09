# Script para iniciar desarrollo con Tailwind CSS en modo watch y ASP.NET con Hot Reload

# Limpiar puertos en uso
Write-Host "Verificando puertos..." -ForegroundColor Cyan
$ports = @(5187, 5188, 7155, 7156)
foreach ($port in $ports) {
    $connection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($connection) {
        $processId = $connection.OwningProcess | Select-Object -First 1
        Write-Host "Liberando puerto $port (PID: $processId)..." -ForegroundColor Yellow
        Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "`n==================================================" -ForegroundColor Cyan
Write-Host "  Iniciando entorno de desarrollo" -ForegroundColor Green
Write-Host "  Presiona Ctrl+C para detener todos los procesos" -ForegroundColor Yellow
Write-Host "==================================================`n" -ForegroundColor Cyan

# Cambiar al directorio del proyecto
Set-Location "C:\Users\Rpg40\source\repos\JobTI\WebAppRazor"

# Iniciar Tailwind CSS en un Job
Write-Host "[1/2] Iniciando Tailwind CSS..." -ForegroundColor Green
$tailwindJob = Start-Job -ScriptBlock {
    Set-Location "C:\Users\Rpg40\source\repos\JobTI\WebAppRazor"
    npm run watch:css
}

Start-Sleep -Seconds 2

# Mostrar salida del job de Tailwind en segundo plano
$tailwindJob | Receive-Job

Write-Host "[2/2] Iniciando ASP.NET con Hot Reload...`n" -ForegroundColor Green

# Función para limpiar al salir
$cleanup = {
    Write-Host "`n`nDeteniendo procesos..." -ForegroundColor Yellow

    # Detener job de Tailwind
    Get-Job | Stop-Job -ErrorAction SilentlyContinue
    Get-Job | Remove-Job -ErrorAction SilentlyContinue

    # Limpiar procesos de npm si quedaron
    Get-Process -Name node -ErrorAction SilentlyContinue | Where-Object { 
        $_.Path -like "*WebAppRazor*" 
    } | Stop-Process -Force -ErrorAction SilentlyContinue

    Write-Host "Todos los procesos detenidos." -ForegroundColor Green
    exit
}

# Registrar limpieza al presionar Ctrl+C
Register-EngineEvent -SourceIdentifier PowerShell.Exiting -Action $cleanup | Out-Null

try {
    # Ejecutar dotnet watch (este bloquea hasta Ctrl+C)
    dotnet watch run
}
finally {
    # Ejecutar limpieza
    & $cleanup
}
