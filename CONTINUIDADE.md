# Continuidade do projeto MyBank

Estado curto do projeto. O diário e as referências dos chats ficam em `log.md`.

## Objetivo

Projeto de estudo em C# Windows Forms (.NET Framework 4.7.2, x86; migrado de VB.NET em 25/11/2026), com cadastro bancário, depósito, saque, extrato e impressão. Solution oficial: `MyBank\CadContaBancaria.sln`.

## Estado atual e ponto de retomada

- 25/11/2026: **projeto migrado para C#** (`log.md`, 2026-11-25-10), já com as correções e a limpeza do mesmo dia (-02 a -09). Unificado na `main` em 30/11/2026 (`log.md`, -15); branches de trabalho apagadas.
- VB.NET encerrado. A versão VB final (corrigida e limpa) está só em `MyBank_VBNet_2026-11-25.zip`; o legado comentado está nos commits `9073231` e `11b717e` (tag `vb-legado-11b717e`).
- **Retomar por:** exceção ao gravar conta nova (pendência 1).
- Fluxo: Form → interface BLL → implementação BLL → ICrudGenerico/CrudGenerico → MySQL. Os modais recebem conta e `IBLLMovimentacao` pelo construtor. O cadastro não edita saldo. Encapsulamento e acoplamento (termos do usuário) preservados na migração.
- Falhas esperadas marcadas com `Movimentacao.FalhaEsperada` viram aviso; falhas técnicas seguem `GravarErro` e `EMensagemErro`.

| Estado | C# em 25/11 |
|---|---|
| Compilou (Debug/Release) | Sim, 0 erros e 0 avisos |
| Comparado ao VB, CRUD simulado | Sim, antes de criar `relatorios_temp` e da recompilação final |
| Executou | `.exe` abriu e carregou o combo; gravações no MySQL, impressão e designer não testados pela IA. [relatado] usuário editou, depositou, sacou e cadastrou sem problema; saldo correto; imprimir deu exceção |
| Aprovado pelo usuário | Parcial ("aparentemente tudo certo"); botão Imprimir desativado ainda não visto por ele |

## Pendências (em ordem, quando solicitado)

1. Exceção ao gravar conta nova (VS para em `Globais` 1071, conexão Erros): a pilha aponta o `catch` de `CmdCadastrarConta_Click` (linha 255), mas o breakpoint ali não parou na tentativa seguinte; os dados ficam gravados e o segundo clique mostra "CPF já cadastrado" (hipótese: `_conta` nulo na linha 171; `log.md`, -14). Próximo: reproduzir com CPF novo e capturar o `ex`. Testes restantes do usuário, em base de teste: botão Imprimir esmaecido, extrato, excluir com movimentações (avisa e não apaga) e sem, foto; abrir `FrmSaque` e `FrmDeposito` no designer (o `FrmCadastroConta` já abriu).
2. Confirmar com o usuário a edição da conta 672206107, vista com o programa aberto pelo teste da IA (sem clique da IA).
3. Decidir se cópias antigas e ZIPs versionados em `9073231` saem da árvore; apagar as pastas vazias `My Project` e `System\Runtime`.
4. Refatorações opcionais (`log.md`, -09): mensagens nas BLLs de cadastro, duplicação `FrmSaque`/`FrmDeposito`, geradores de código, `Thread.Sleep`.
5. Impressão: botão desativado (`CmdImprimir.Enabled = false` no designer) até haver implementação real; causa da exceção não diagnosticada (`log.md`, -13). Relatórios futuros: `GerarDataTable*`, `ObterDataTable*` e o trecho comentado de `Imprimir` ficam (não são sujeira); erros do trecho antigo em `log.md`, -07.
6. Definir uma base de conhecimento para .NET/C#.

## Decisões em vigor

- Designer dos formulários: VS 2026 com "Windows Forms out-of-process designer for .NET Framework projects" (o designer padrão, de 64 bits, não carrega a `EcleticaBox` x86); VS 2019 (32 bits) como alternativa (`log.md`, -14).
- Só C#; nada mais em VB.NET.
- Usar apenas os métodos de CRUD já empregados; transação, `FOR UPDATE`, concorrência e `AUTO_INCREMENT` ficam para estudo futuro de `Globais.dll` (gravação parcial é limitação conhecida).
- Conta com movimentações não é excluída.
- Testes da IA: não gerar executáveis na pasta temporária (Kaspersky removeu arquivos, relatado); não contornar o antivírus.
