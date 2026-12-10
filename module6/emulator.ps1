# Запуск эмулятора TransferSimulator для модуля 6.
$javaHome = "C:\Program Files\Eclipse Adoptium\jre-21.0.13.10002-hotspot"
if (Test-Path $javaHome) {
    $env:JAVA_HOME = $javaHome
}

$emulator = "C:\Users\Yakov\Desktop\Прил_В5_КОД 09.02.07-5-2026-ПУ\Модуль 6\Прил_4_В5_КОД 09.02.07-5-2026-М6\TransferSimulator.exe"
# Резервный локальный эмулятор: нужен, если оригинальный TransferSimulator.exe отсутствует.
$fallback = Join-Path $PSScriptRoot "mock_transfer_simulator.py"

if (Get-NetTCPConnection -LocalPort 4444 -State Listen -ErrorAction SilentlyContinue) {
    Write-Host "Эмулятор уже запущен (порт 4444 занят)."
} elseif (Test-Path $emulator) {
    Start-Process -FilePath $emulator
    Start-Sleep -Seconds 8
} elseif (Test-Path $fallback) {
    Write-Host "TransferSimulator.exe не найден, запускаю локальную заглушку."
    Start-Process -FilePath "python" -ArgumentList "`"$fallback`"" -WindowStyle Hidden
    Start-Sleep -Seconds 2
} else {
    throw "Не найден ни TransferSimulator.exe, ни mock_transfer_simulator.py."
}

try {
    $response = Invoke-WebRequest "http://localhost:4444/TransferSimulator/inn" -UseBasicParsing -TimeoutSec 5
    Write-Host "API готов: $($response.Content)"
} catch {
    Write-Host "Ошибка: $($_.Exception.Message)" -ForegroundColor Red
}
