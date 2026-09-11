$ErrorActionPreference = 'Stop'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -latest -products '*' -find 'MSBuild\**\Bin\Roslyn\vbc.exe' | Select-Object -First 1
if (-not $compiler) { throw 'Compilador VB do Visual Studio não encontrado.' }
$testOutput = Join-Path $PSScriptRoot 'testes-executados'
New-Item -ItemType Directory -Force $testOutput | Out-Null
$bll = Join-Path $PSScriptRoot 'MyBank\BLLCadContaBancaria'
$sources = @(
    (Join-Path $PSScriptRoot 'TestesMovimentacao.vb'),
    (Join-Path $bll 'Entidades\EBLLContaBancaria.vb'),
    (Join-Path $bll 'Entidades\EBLLMovimentacao.vb'),
    (Join-Path $bll 'Interfaces\IBLLMovimentacao.vb'),
    (Join-Path $bll 'Implementacao\BLLMovimentacao.vb')
)
$exe = Join-Path $testOutput 'TestesMovimentacao.exe'
& $compiler /nologo /target:exe "/out:$exe" /imports:System,System.Collections.Generic /r:System.dll /r:System.Core.dll @sources
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação dos testes.' }
& $exe
if ($LASTEXITCODE -ne 0) { throw 'Falha nos testes.' }
