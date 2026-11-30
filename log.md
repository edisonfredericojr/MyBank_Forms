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

### 2026-11-25-01 — Avaliação das limitações conhecidas (sem alterar código)
- Pedido e escopo: seguir com atomicidade, concorrência, cadastro/exclusão e IDs `MAX + 1`.
- Alterações e arquivos: só `log.md` e `CONTINUIDADE.md`.
- [observado, metadados/IL de `Globais.dll`] `Conexao.IniciaTransacao(Tipo_Banco, IsolationLevel)`, `FinalizaTransacao` (Commit) e `CancelaTransacao` são públicos e estáticos. `Inserir`, `Atualizar`, `Deletar` e `ExecutaComando` de `CrudGenerico` obtêm conexão por `Conexao.ObterConexaoMySQL` e consultam `Conexao.listaTransacoes`. [hipótese forte, não executada] as gravações participam da transação aberta.
- [observado, fontes] `ExcluirContaBancaria` (form) captura a exceção e não a relança: o chamador mostra sucesso mesmo com falha; os retornos de `Deletar` são ignorados. A exclusão filtra `contas_bancarias` por `codigo_cliente` e não apaga `transacoes`.
- [hipótese, depende de FK] com `MAX + 1`, excluir a conta de maior código e criar outra reutiliza o código e a nova herda o extrato antigo.
- Decisões: nenhuma; proposta aguarda o usuário.
- Verificações e estados: nada compilado nem executado; banco não acessado.
- Pendências e próximo passo: obter o esquema (`SHOW CREATE TABLE` das 4 tabelas) e decidir o lote 1.

### 2026-11-25-02 — Correções dentro do CRUD já utilizado
- Pedido e escopo: seguir com as melhorias usando só as chamadas de CRUD já presentes no projeto.
- Alterações e arquivos: `BLLCadContasBancarias.vb` (bloqueia exclusão com movimentações; `GerarCodigoConta` considera também `transacoes`; confere retorno de `Deletar`), `BLLCadCliente.vb` e `BLLCadEndereco.vb` (conferem retorno de `Deletar`), `FrmCadastroConta.vb` (exclusão propaga falha; aviso de regra; mensagens de cadastro parcial).
- Decisões e motivo: transação, `FOR UPDATE` e demais recursos de `Globais.dll` ficam para estudo futuro (decisão do usuário). Conta com movimentações não é excluída, para preservar o histórico.
- Verificações e estados: compilou Debug e Release (0 erros, 0 avisos). Não executado; não aprovado pelo usuário.
- Evidências e limitações: [observado no IL] `Deletar` ignora a contagem de linhas e devolve True após executar. Gravação parcial e concorrência permanecem. A busca do maior código não elimina a concorrência do `MAX + 1`.
- Pendências e próximo passo: testar exclusão com e sem movimentações e cadastro novo.

### 2026-11-25-03 — Limpeza do código comentado (etapa 1)
- Pedido e escopo: "Sim, remover tudo" (código comentado); comentários válidos e anotações de estudo mantidos.
- Alterações e arquivos: 716 linhas removidas (código comentado e linhas em branco vizinhas) em 9 arquivos `.vb`; excluídos `BLLDeposito`, `BLLSaque`, `EBLLDeposito`, `EBLLSaque`, `EBLLTransacaoBancaria`, `IPersistenciaMovimentacao` (todos comentados) e suas linhas `None` no `.vbproj`.
- Decisões e motivo: exceção pontual à regra do legado no `AGENTS.md`, que permanece sem alteração por decisão do usuário; o material antigo é consultado pelos commits no GitHub.
- Verificações e estados: linhas de código ativo idênticas antes/depois (comparação automática); compilou Debug e Release (0 erros, 0 avisos). Não executado; não aprovado pelo usuário; sem commit.
- Evidências: [observado, `git ls-remote`] `9073231`, `11b717e` e `bcf5c65` estão no GitHub. `7ea2ef2` está só local.
- Pendências e próximo passo: etapa 2, código ativo sem uso, item a item: `BLLGeradorIDs` + `_geraDados`; `_codigoReferenciaAtual`, `_codigoCliente`, `_codigoEndereco`, `_codigoConta` (BLLCadContasBancarias); `_tpBanco` (FrmCadastroConta); três `ObterDataTable*` sem chamador (BLLEstruturaDataTable); `ObterNumeroConta`.

### 2026-11-25-04 — Limpeza do código ativo sem uso (etapa 2)
- Pedido e escopo: "prosseguir" com os itens listados em 2026-11-25-03.
- Alterações e arquivos: excluído `BLLGeradorIDs.vb` (e entrada no `.vbproj`); removidos `_geraDados`, `_codigoReferenciaAtual`, `_codigoCliente`, `_codigoEndereco`, `_codigoConta`, `ObterNumeroConta` (classe e interface), `ObterDataTableContas/Clientes/Enderecos` e `_tpBanco`.
- Verificações e estados: busca nas fontes confirmou ausência de uso; compilou Debug e Release (resultado registrado na resposta da sessão: 0 erros, 0 avisos). Não executado; não aprovado pelo usuário; sem commit.
- Evidências e limitações: `GerarDataTableContasBancarias/Clientes/Enderecos` ficaram sem chamador, mas integram `IBLLEstruturaDataTable`; não estavam na lista e foram mantidas.
- Pendências e próximo passo: testes do usuário; decidir as três `GerarDataTable*`.

### 2026-11-25-05 — Intenção das `GerarDataTable*` (relatado pelo usuário)
- [relatado] `GerarDataTableContasBancarias/Clientes/Enderecos` foram pensadas para relatórios futuros, não finalizados. Corrige a dedução da sessão de que seriam uma primeira versão substituída da impressão.
- Decisões: não tratar como código morto; mantidas. Nenhum código alterado.
- Evidências e limitações: os acessos `ObterDataTableContas/Clientes/Enderecos` foram removidos em 2026-11-25-04 e o trecho comentado de `Imprimir` em -03; estão em `9073231`. `GerarDataTableEnderecos` sobrescreve o nome da tabela com `contas_bancarias`: corrigir quando o relatório for feito.
- Pendências e próximo passo: usuário decide se os três acessos voltam agora ou com os relatórios.

### 2026-11-25-06 — Restauração das `ObterDataTable*`
- Pedido e escopo: "Sim, restaurar".
- Alterações e arquivos: `BLLEstruturaDataTable.vb` voltou ao conteúdo do commit (`ObterDataTableContas/Clientes/Enderecos`).
- Verificações e estados: compilou Debug e Release (0 erros, 0 avisos). Não executado; não aprovado pelo usuário; sem commit.
- Pendências e próximo passo: relatórios futuros; corrigir o nome da tabela em `GerarDataTableEnderecos` junto com o relatório dela.

### 2026-11-25-07 — Nome da tabela em `GerarDataTableEnderecos`
- Pedido e escopo: corrigir o nome da tabela e o trecho antigo de `Imprimir`.
- Alterações e arquivos: `BLLEstruturaDataTable.vb`: removida a linha que trocava o nome para `contas_bancarias`; fica `enderecos_clientes`.
- Verificações e estados: compilação Debug e Release executada na sessão (resultado na resposta). Não executado; não aprovado pelo usuário; sem commit.
- Evidências e limitações: [observado em `9073231`] o trecho antigo testa `dt_contas` no lugar de `dt_clientes`/`dt_enderecos`, usa `estruturaDadosClientes` para endereços, nomeia a tabela como `enderecos` e depende de consultas removidas e de `EBLLConta`, que não existe mais.
- Pendências e próximo passo: usuário decide como o trecho de `Imprimir` volta.

### 2026-11-25-08 — Retorno do trecho comentado de `Imprimir`
- Pedido e escopo: devolver, comentado, o que saiu da impressão; não implementar agora.
- Alterações e arquivos: `BLLCadContasBancarias.vb`: voltaram, comentados e sem alteração, o trecho de `Imprimir` e `ObterTodasContas/Clientes/Enderecos`.
- Verificações e estados: trecho idêntico ao do commit (diff); compilou Debug e Release (0 erros, 0 avisos). Não executado; não aprovado pelo usuário; sem commit.
- Evidências e limitações: os erros do trecho antigo (2026-11-25-07) continuam nele; corrigir ao implementar os relatórios. Não tratar esse bloco como sujeira.

### 2026-11-25-09 — Limpeza dos resíduos pequenos
- Pedido e escopo: "Sim, limpar".
- Alterações e arquivos: removidos `Return True` inalcançável e `entradas` sem uso (`BLLCadContasBancarias`, `BLLCadCliente`, `BLLCadEndereco`), `Debug.Print` (`FrmCadastroConta`) e nove `Imports` redundantes; corrigido o comentário vírgula/ponto em `FrmSaque` e `FrmDeposito`.
- Verificações e estados: cada `Imports` removido só após compilar sem ele; compilou Debug e Release (0 erros, 0 avisos). Não executado; não aprovado pelo usuário; sem commit.
- Evidências e limitações: `Globais` e `EcleticaBox` já são importados no nível do projeto em `CadContaBancaria.vbproj`.
- Pendências e próximo passo: testes do usuário e commit. Não mexidos: `MyBank - Copia.vbproj` e `System/Runtime/Intrinsics.vb` (usuário decide). Refatorações opcionais: mensagens nas BLLs de cadastro, `FrmSaque`/`FrmDeposito` duplicados, geradores de código, `Thread.Sleep`.

### 2026-11-25-10 — Migração de VB.NET para C#
- Pedido e escopo: converter 100% do projeto para C#, no mesmo lugar, mantendo cópia zipada do VB; desenvolvimento e estudo passam a ser só em C#.
- Alterações e arquivos: `MyBank_VBNet_2026-11-25.zip` (51 arquivos, conferidos por hash); `MyBank\` com `.csproj`, `.cs`, `Program.cs` e `Properties\`; todos os `.vb`, `.vbproj` e `My Project` retirados (inclui `MyBank - Copia.vbproj` e `Intrinsics.vb`). Novo: `BLLTratamentoErro.cs` (equivalente a `Err.Number` e `My.Application`).
- Decisões e motivo: mesmos nomes, camadas, interfaces e injeção pelo construtor; .NET Framework 4.7.2 x86 por causa das DLLs locais; estouro aritmético verificado, como no VB. `Imprimir` cria `relatorios_temp`, exigida por `Globais` e ausente na pasta oficial.
- Verificações e estados: compilou Debug e Release (0 erros, 0 avisos). Mesmo teste contra VB e C# com CRUD simulado: 442 casos de BLL, cerca de 29 mil linhas com validações, DataTables, propriedades, eventos e estados dos três formulários. O `.exe` C# abriu, carregou o combo e fechou sem erro. A comparação foi anterior à criação de `relatorios_temp` e a uma recompilação final.
- Evidências e limitações: diferenças: número residencial sem dígitos devolve False (VB lançava exceção); texto de um erro de conversão de DBNull. No teste de impressão VB e C# falharam igual por falta de `relatorios_temp`; a impressão não foi confirmada depois da correção. Não testados com MySQL pela IA: cadastro, edição, exclusão, depósito e saque. Na abertura do `.exe` apareceu "Conta bancária editada com sucesso!" (conta 672206107) sem clique da IA; origem provável: uso pelo usuário, a confirmar.
- Incidente: [relatado] o Kaspersky removeu arquivos da pasta temporária durante os testes; a IA parou os testes e apagou seus executáveis. [observado] projeto, DLLs compiladas e zip íntegros.
- Pendências e próximo passo: testes do usuário; aprovar o ajuste do `AGENTS.md`; commit. Pastas vazias `My Project` e `System\Runtime` não puderam ser removidas.

### 2026-11-25-11 — `AGENTS.md` ajustado para C#
- Pedido e escopo: aprovação do diff mostrado na conversa ("Sim, ajustar").
- Alterações e arquivos: `AGENTS.md` (linguagem, projetos `.csproj`, VB só para consulta). Código não alterado.
- Pendências e próximo passo: testes do usuário no C#; commit.

### 2026-11-25-12 — Fechamento da sessão
- Pedido e escopo: `/fechar-sessao`, após dúvida sobre os conceitos e o "100% migrado".
- Alterações e arquivos: `CONTINUIDADE.md` reescrito (estado curto, sem o histórico do VB) e esta entrada. Código não alterado.
- Decisões e motivo: nenhuma nova; as da sessão estão nas entradas -01 a -11.
- Descobertas: o usuário confirmou que os termos que usa são acoplamento e encapsulamento (`MyBank-conversa-completa.md`, 09/09; commit `bcf5c65`). O palpite "coesão" da IA estava errado. [observado] os dois se mantêm no C#: implementação explícita das interfaces, campos privados e formulários por `IBLL...`.
- Verificações e estados: compilou sim (Debug/Release); executou parcial (abertura do `.exe`); aprovado pelo usuário não; commit não.
- Evidências e limitações: 29 arquivos `.cs`, nenhum `.vb` na pasta oficial; `BLLTratamentoErro.cs` usa a biblioteca `Microsoft.VisualBasic`. Sem base de conhecimento definida: `wiki` e lint não executados.
- Pendências e próximo passo: ver `CONTINUIDADE.md` (testes do usuário no C#).

### 2026-11-25-13 — Testes do usuário e botão Imprimir desativado
- Pedido e escopo: [relatado] edição, depósito, saque e cadastro novo certos, saldo correto; exclusão não testada; Imprimir lança exceção. Pedido: aviso amigável ou botão desativado até existir implementação.
- Alterações e arquivos: `FrmCadastroConta.Designer.cs`: `CmdImprimir.Enabled = false`. Código de impressão mantido.
- Evidências e limitações: [observado] `Imprimir` tem caminho ativo além do trecho comentado; `contas_bancarias.xml` foi gravado em `bin\Debugelatorios_temp` (17:51), então a falha seria posterior, se for da mesma tentativa. [observado] em falha, `Imprimir` devolve `false` e o formulário o converte para `ReportDocument`, o que gera um segundo erro. [hipótese] falta `useLegacyV2RuntimeActivationPolicy` no `App.config` (exigência comum do Crystal em .NET 4); texto da exceção não obtido.
- Verificações e estados: compilou Debug e Release (0 erros, 0 avisos). Não executado pela IA; aprovação visual do botão pendente; sem commit.
- Pendências e próximo passo: ao implementar a impressão, obter o texto da exceção, tratar o retorno `false` e reativar o botão.

### 2026-11-25-14 — Designer do `FrmCadastroConta` não abre; exceção ao gravar conta
- Pedido e escopo: [relatado, prints] (a) ao gravar conta nova o VS para em `Globais` linha 1071: conexão "Erros" não carregada; (b) o designer não abre: "The base class 'EcleticaBox.EForm' could not be loaded".
- Evidências: [observado] VB (zip) e C# configuram só `DadosConexaoGenerica`; a conexão "Erros" nunca foi configurada, nem no VB. A 1071 roda dentro de `GravarErro`, então é consequência de outra exceção, ainda não identificada (pedida a pilha e o `ex`). [observado] `EcleticaBox.dll` e `Globais.dll` são x86; referência e `PlatformTarget` x86 iguais no `.vbproj` e no `.csproj`. [hipótese] o designer do VS 18 (64 bits) não carrega controles x86 no próprio processo; não se sabe se o designer VB abria nesta mesma versão.
- Verificações e estados: nenhuma alteração de código.
- Pendências e próximo passo: pilha e exceção original da gravação; testar o designer após Recompilar, no designer fora de processo ou no VS 2019 (32 bits).
- Complemento: [relatado] no VS 2019 (32 bits) o designer do `FrmCadastroConta` abriu normalmente. Confirma a causa: VS 18 (64 bits) não carrega a `EcleticaBox` x86 no designer. Não é defeito da migração. Usar o VS 2019 para o designer.
- Complemento 2: [relatado, print] no VS 2026 o designer abriu com "Windows Forms out-of-process designer for .NET Framework projects". Fica como forma preferida; VS 2019 como alternativa. Ao salvar no designer, o VS reformata `Designer.cs` e `.resx` (só formatação, conferido no diff do VS 2019).
- Complemento 3: [observado, pilha do usuário] a 1071 vem do `catch` de `CmdCadastrarConta_Click` (linha 255). [relatado] após o erro os dados ficam gravados e aparece "CPF/CNPJ já cadastrado". [hipótese] as três inserções terminam, a exceção ocorre depois (candidata: `_conta` nulo na linha 171, se `CmbNumeroConta_SelectedIndexChanged` zerar `_conta` e não recarregar), o botão continua "Gravar conta" e o segundo clique mostra o aviso de CPF. Lógica idêntica à do VB. Pendente: `ex` no breakpoint da linha 255 e confirmar se houve segundo clique.

### 2026-11-30-15 — Unificação na `main`
- Pedido e escopo: [usuário] tudo na `main` e apagar as outras branches ("Sim, seguir o plano"; "prossiga").
- Situação: `main` = `origin/main` em `bcf5c65`; `saque-deposito-refatoracao` = `main` + 3 commits (2 sem push); `saque-deposito` (remota `implementar-saque-deposito`) só com `11b717e` (VB antigo). PR 8 aberto no GitHub.
- Alterações: as mudanças de layout que o designer gravou (barra `MenuBotoes` sem `Dock` inferior, altura 66, padding, cursor do extrato) foram descartadas, porque o usuário seguiu a recomendação; mantido só `CmdImprimir.Enabled = false`. Compilou Debug e Release (0 erros, 0 avisos).
- Git: commit, push, fast-forward da `main`, tag `vb-legado-11b717e` e exclusão das branches (resultado na entrada seguinte, se houver falha).