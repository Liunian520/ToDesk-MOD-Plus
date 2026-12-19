$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$exe = Join-Path $PSScriptRoot 'ToDeskPrivacyScreen.exe'
if (-not (Test-Path $exe)) {
    Write-Error "未找到可执行文件：$exe，请先运行 build.ps1。"
    exit 1
}

$outFile = Join-Path $env:TEMP ("todesk_privacy_selfcheck_{0}.txt" -f ([guid]::NewGuid().ToString('N')))
if (Test-Path $outFile) { Remove-Item $outFile -Force }

$proc = Start-Process -FilePath $exe -ArgumentList @('--self-test', $outFile) -Wait -PassThru

if (Test-Path $outFile) {
    Get-Content -Path $outFile -Encoding UTF8 | ForEach-Object { Write-Output $_ }
    Remove-Item $outFile -Force -ErrorAction SilentlyContinue
} else {
    Write-Error '自检未生成输出报告。'
    exit 1
}

exit $proc.ExitCode
