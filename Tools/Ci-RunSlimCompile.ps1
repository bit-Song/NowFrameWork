param(
    [string]$Project = ""
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if ([string]::IsNullOrEmpty($Project)) { $Project = Join-Path $root 'NowFrameWork' }

$editor = $env:TUANJIE_EDITOR_PATH
if ([string]::IsNullOrEmpty($editor)) { throw "未设置 TUANJIE_EDITOR_PATH" }
if (-not (Test-Path $editor)) { throw "找不到团结编辑器: $editor" }

$out = Join-Path $root 'NowFrameWork/Build/Slim'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'compile.log'
if (Test-Path $log) { Remove-Item $log -Force }

Write-Host "[slim] 编译开始: $Project"
$arguments = @('-batchmode', '-nographics', '-quit', '-projectPath', $Project, '-logFile', $log)
$process = Start-Process -FilePath $editor -ArgumentList $arguments -Wait -PassThru -NoNewWindow

if (Test-Path $log) {
    $errors = Select-String -Path $log -Pattern 'error CS' | ForEach-Object { $_.Line.Trim() }
    if ($errors) {
        $errors | Select-Object -First 20 | ForEach-Object { Write-Host "[slim] $_" }
        throw "编译存在错误"
    }
}

if ($process.ExitCode -ne 0) { throw "编辑器退出码 $($process.ExitCode)" }

Write-Host "[slim] 编译通过"
