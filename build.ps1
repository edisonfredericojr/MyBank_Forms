# Compila a solution oficial (MyBank\CadContaBancaria.sln) em Debug e Release, com avisos tratados como erros.
# Uso: .\build.ps1            (Debug e Release)
#      .\build.ps1 Debug      (só uma configuração)
# Sai com código diferente de 0 se alguma configuração falhar ou gerar aviso.
param([string[]]$Configuracoes = @('Debug', 'Release'))

$ErrorActionPreference = 'Stop'
$raiz = $PSScriptRoot
$sln = Join-Path $raiz 'MyBank\CadContaBancaria.sln'

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path $vswhere)) { throw "vswhere.exe não encontrado: $vswhere" }
$msbuild = & $vswhere -latest -prerelease -products * -requires Microsoft.Component.MSBuild `
    -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild não encontrado pelo vswhere.' }

$falhas = @()
foreach ($c in $Configuracoes) {
    Write-Host "=== $c ($msbuild)"
    & $msbuild $sln -t:Build "-p:Configuration=$c" '-p:Platform=Any CPU' -warnAsError -nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { $falhas += $c }
}

if ($falhas.Count -gt 0) {
    Write-Host "FALHOU: $($falhas -join ', ')" -ForegroundColor Red
    exit 1
}
Write-Host "OK: $($Configuracoes -join ', ') sem erros e sem avisos" -ForegroundColor Green
