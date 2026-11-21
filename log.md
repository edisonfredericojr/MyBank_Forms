# Log do projeto MyBank (só acréscimos)

Diário de trabalho. Novas entradas no fim. Ler por busca, não por inteiro.

Modelo de entrada:
```
### AAAA-MM-DD-NN — <título curto>
- Pedido e escopo:
- Alterações e arquivos:
- Decisões e motivo:
- Verificações e estados (compilou / executou / aprovado):
- Evidências e limitações:
- Pendências e próximo passo:
```

### 2026-09-09/11 — Histórico no Codex (resumo retroativo)
- Fonte: relatórios em `C:\Users\Edison\Documents\Codex\2026-09-09` e `2026-09-11` (não reexecutados aqui).
- 09/09: auditoria (`Auditoria-MyBank.md`) e refatoração etapa 1.
- 11/09: refatoração do fluxo de movimentação (`Relatorio-refatoracao.md`); ajuste de mensagens com a marca
  `Movimentacao.FalhaEsperada` (`Relatorio-mensagens.md`); identificação da solution oficial
  `MyBank\CadContaBancaria.sln` (`MyBank-analise-diretorio-oficial.md`). Commit `9073231`.
- Estados relatados: compilou Debug/Release (0 erros/avisos); 35 verificações com CRUD simulado. Não executado com
  MySQL real; não aprovado visualmente.

### 2026-11-17-01 — Migração da continuidade para o Claude Code
- Pedido e escopo: seguir o projeto a partir do ponto refatorado, usando o material do Codex.
- Alterações e arquivos: criados `AGENTS.md`, `CONTINUIDADE.md`, `log.md` na raiz do repositório. Código não alterado.
- Verificações e estados: observado que `MyBank\` (oficial) contém `FalhaEsperada` em `BLLMovimentacao.vb`,
  `FrmDeposito.vb` e `FrmSaque.vb`; branch `saque-deposito-refatoracao` limpa em `9073231`. Nada compilado nesta sessão.
- Pendências e próximo passo: ver `CONTINUIDADE.md` (recompilar, homologar com MySQL de teste).
- Atualização: o usuário relatou ter feito os testes manuais da refatoração (estado "executou", relatado; cenários e
  resultados não detalhados). Fase atual: só se inteirar do projeto, sem implementação.


### 2026-11-21-01 — Encerramento e consolidação dos chats MyBank

- Pedido e escopo: reunir as cinco tarefas do Codex sobre MyBank com a continuidade já registrada em 17/11 no Claude Code. A consolidação cobre decisões, evidências, estados de verificação e retomada.
- Alterações e arquivos: atualização de `CONTINUIDADE.md` e acréscimo desta entrada em `log.md`.
- **Auditar arquitetura bancária .NET** (`01a0892a-f02a-74c0-9fea-f4f4b900ac02`, 09/09) [documentado]. O legado alterava objetos de saldo temporários; o extrato lia listas em memória de outra instância e a edição podia sobrescrever o saldo. O primeiro incremento isolou a BLL nova e protegeu o saldo no cadastro. Passaram 13 testes isolados; naquele incremento, a solução completa e os botões ainda não estavam validados/migrados. Fontes: `Auditoria-MyBank.md`, `Refatoracao-etapa-1.md` e `MyBank-conversa-completa.md` (inclui a conversa de origem “Perfil de desenvolvimento .NET”).
- **Refatorar fluxo de movimentações** (`01a08e71-980a-73b1-8085-d2da8192f973`, 11/09) [documentado]. `Creditar`, `Debitar` e `ObterExtrato` passaram a usar a conta selecionada e o CRUD existente. Sem DAL/Repository adicional; `IPersistenciaMovimentacao` e classes legadas ficaram comentadas e fora da compilação, como `None`, para estudo. Conta nova nasce com saldo zero; edição não grava saldo. Lançamentos usam `codigo_conta`, data/ID preenchidos pelo banco, tipos 1/2 e ordenação por data/ID. Extrato mostra observação e saldo atual; saldo acumulado exigiria fonte histórica confiável. Debug/Release sem erros ou avisos e 29 verificações com CRUD simulado. Fonte: `Relatorio-refatoracao.md`.
- **Ajustar mensagens de movimentação** (`01a08e98-a909-7333-8b8d-0ae0ca485df4`, 11/09) [documentado]. A BLL sinaliza falhas esperadas em `Exception.Data`; os formulários exibem `AVISO` nesses casos quando não há `InnerException`, `INFORMACAO` no sucesso e `GravarErro`/ `EMensagemErro` nas demais exceções. Se a inclusão do lançamento falhar após atualização de saldo, orientar conferência antes de repetir; exceções técnicas preservam a causa. Debug/Release sem erros ou avisos e 35 verificações com CRUD simulado; sem MySQL real nesse ajuste. Fonte: `Relatorio-mensagens.md`.
- **Inspecionar solution MYBANK atual** (`01a090dd-889f-7a72-b2da-1d6786f250c2`, 11/09) [documentado]. A solution oficial foi confirmada em `D:\Projetos_DEV\MyBank_Forms\MyBank\CadContaBancaria.sln` pelas classes e pelas mensagens. `MyBank-refatorado_V1`, `MyBank_old_100926`, `OLD_CadContaBancaria_OLD` e ZIPs são referências históricas. Inspeção estrutural sem build. Fonte: `MyBank-analise-diretorio-oficial.md`.
- **Comparar branches do MyBank** (`01a09121-d521-7442-8333-1fd7af25b48c`, 11/09 e fechamento em 21/11). [documentado] Na comparação original, as branches ainda estavam em `bcf5c65`; o antigo tinha dez arquivos modificados e a referência nova estava na subárvore `MyBank/` do stash `af976403`. Nenhuma funcionalidade antiga exclusiva exigia portabilidade: entidade, rotinas e extrato antigos foram substituídos; código de conta, cadastro, consultas, exclusão, validações e impressão tiveram seus fluxos preservados/ajustados. Saldo por linha e cores/espaçamento do extrato ficaram como decisões opcionais de apresentação. Para o estudo, decidiu-se preservar os dois marcos em commits separados, sem merge. [observado, 21/11] `11b717e` e `9073231` confirmados como filhos diretos de `bcf5c65`, em branches distintas e alinhados às referências remotas locais. A marca de falhas aparece na BLL e nos dois formulários em `9073231`; não houve consulta à rede.
- Verificações e estados: compilação Debug/Release e testes simulados são evidência histórica dos relatórios; neste fechamento não houve build nem execução de formulários/MySQL. Em 17/11 o usuário relatou testes manuais; os cenários, resultados e a aprovação formal permanecem sem registro. Apenas os arquivos do projeto e as referências Git locais foram verificados nesta sessão.
- Evidências e limitações: relatórios em `C:\Users\Edison\Documents\Codex\2026-09-09` e `C:\Users\Edison\Documents\Codex\2026-09-11`, nas pastas `outputs` das tarefas correspondentes. Saldo e lançamento são gravados em duas chamadas independentes, com risco de gravação parcial e concorrência. Cadastro/exclusão também envolvem múltiplas gravações; IDs por `MAX + 1` e exclusão por cliente merecem verificação.
- Pendências e próximo passo: registrar os cenários manuais já feitos e, quando solicitado, homologar os restantes em base de teste. A base .NET/VB permanece a definir conforme o `AGENTS.md`. Nenhuma skill precisa ser criada para guardar este histórico; `fechar-sessao` organiza a memória do projeto e `wiki` recebe o conhecimento reaproveitável quando houver base designada.
