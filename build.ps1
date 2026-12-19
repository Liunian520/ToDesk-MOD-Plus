$ErrorActionPreference = 'Stop'

$csc64 = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$csc32 = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$csc = if (Test-Path $csc64) { $csc64 } elseif (Test-Path $csc32) { $csc32 } else { $null }

if (-not $csc) {
    Write-Error '未找到 .NET Framework 4.x 编译器 csc.exe。'
    exit 1
}

$src = Join-Path $PSScriptRoot 'ToDeskPrivacyScreen.cs'
$out = Join-Path $PSScriptRoot 'ToDeskPrivacyScreen.exe'

if (-not (Test-Path $src)) {
    Write-Error "未找到源码文件：$src"
    exit 1
}

& $csc /nologo /optimize+ /target:winexe /utf8output /out:$out /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.dll $src
if ($LASTEXITCODE -ne 0) {
    Write-Error "编译失败，退出码：$LASTEXITCODE"
    exit $LASTEXITCODE
}

$info = Get-Item $out
Write-Host ("编译成功: {0} ({1:N0} bytes)" -f $info.FullName, $info.Length)
