# 用 Unity batchmode 构建 Windows x64
param([string]$Unity = 'C:\Program Files\Unity\Hub\Editor\2019.1.0f2\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$log = Join-Path $root 'build.log'
if (-not (Test-Path $Unity)) { throw "找不到 Unity：$Unity" }
& $Unity -batchmode -quit -projectPath $root -executeMethod BuildRMG.BuildWindows -buildTarget Win64 -logFile $log
if ($LASTEXITCODE -ne 0) { Get-Content $log -Tail 40; throw '构建失败' }
Write-Host "完成：$root\Build\RMG100F.exe"