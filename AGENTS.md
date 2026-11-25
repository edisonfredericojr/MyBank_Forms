# Instruções do projeto MyBank

Cadastro de contas bancárias em C# Windows Forms (.NET Framework 4.7.2, x86), estrutura de 3 camadas
(Form → interface BLL → implementação BLL → ICrudGenerico/CrudGenerico → MySQL).

Este diretório é compartilhado entre plataformas e contas de IA. A memória do projeto fica nos arquivos, não no
histórico do chat.

Base de conhecimento: a definir (nenhuma base de .NET/C# existe ainda; perguntar antes de criar
`D:\Projetos\Base-<Assunto>`).

## Solution oficial
- Trabalhar somente em `MyBank\CadContaBancaria.sln` (projetos `MyBank\MyBank\CadContaBancaria.csproj` e
  `MyBank\BLLCadContaBancaria\BLLCadContaBancaria.csproj`). VB.NET encerrado em 25/11/2026: só consulta
  (`MyBank_VBNet_2026-11-25.zip` e commits).
- `MyBank-refatorado_V1\`, `MyBank_old_100926\`, `OLD_CadContaBancaria_OLD\` e os `.zip` na raiz são versões
  antigas, só para consulta.
- Dependências locais em `C:\Wineclt\ArquivosSistema` (Ecletica/Globais, CRUD genérico) e Crystal Reports.
- Histórico anterior (sessões no Codex, set/2026): relatórios em
  `C:\Users\Edison\Documents\Codex\2026-09-09\...\outputs` e `C:\Users\Edison\Documents\Codex\2026-09-11\...\outputs`
  (Auditoria-MyBank.md, Relatorio-refatoracao.md, Relatorio-mensagens.md, MyBank-analise-diretorio-oficial.md).

## Convenções de código observadas
- Formulários declaram variáveis pelas interfaces (`IBLL...`), nunca pelas classes `BLL...`; formulários não acessam
  o CRUD diretamente.
- Falhas de regra na BLL: `ArgumentException`/`InvalidOperationException` com a marca
  `Movimentacao.FalhaEsperada` em `Exception.Data` → formulário mostra `EMensagem` AVISO. Demais exceções →
  `GravarErro` + `EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))`.
- Código legado é preservado comentado e incluído no projeto como `None` (decisão do usuário, para estudo).

## Em qualquer plataforma de IA
Se a plataforma não carregar sozinha as preferências globais ou as skills do usuário, leia-as como arquivos:
- Preferências globais: `C:\Users\Edison\.claude\CLAUDE.md`.
- Skills em `C:\Users\Edison\.claude\skills\<nome>\SKILL.md`: `wiki`, `fechar-sessao`, `retro`. Entrevistas: `grilling`
  do plugin do Pocock ou, sem ele, o resumo no `CLAUDE.md` global (seção "Skills do Pocock").

## Ao iniciar
1. Leia `CONTINUIDADE.md` (estado atual e ponto de retomada).
2. Diário: `log.md`, por busca (`grep -n "^### "`), nunca por inteiro.
3. Confira o estado real dos arquivos antes de agir; documentação pode estar desatualizada.
4. Siga o pedido atual do usuário. Um próximo passo documentado não é autorização para executá-lo.

## Durante o trabalho
- Diferencie observado (arquivos/logs), documentado, relatado e hipótese.
- Estados de verificação: compilou (Debug/Release) / executou (formulários + MySQL de teste) / aprovado pelo
  usuário. Um estado não prova o seguinte. Testes com CRUD simulado não provam o MySQL real.
- Nunca alterar dados ou esquema do banco sem pedido explícito.
- Sem credenciais, strings de conexão com senha, tokens ou chaves na documentação.

## Antes de encerrar
Use `/fechar-sessao`: atualizar `CONTINUIDADE.md`, acrescentar entrada no `log.md`; commit só a pedido do usuário.
