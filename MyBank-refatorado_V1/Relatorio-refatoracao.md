# MyBank — refatoração do fluxo de movimentação

Entrega em uma cópia completa da solution `MyBank/CadContaBancaria.sln`. Base: cópia `MyBank-refatorado` da tarefa de 09/09, que contém a solution original e o primeiro incremento. O original foi preservado. Esta entrega não é apenas um pacote de trechos.

## Resultado

O fluxo implementado é Form → interface BLL → implementação BLL → ICrudGenerico/CrudGenerico → MySQL. Não há DAL, Repository ou IPersistenciaMovimentacao ativo.

- `IBLLMovimentacao`: Creditar, Debitar e ObterExtrato por código de conta signed Integer.
- `BLLMovimentacao`: instancia o CRUD diretamente, valida conta, valor positivo, centavos, teto monetário, observação de até 200 caracteres e saldo suficiente consultado no banco. Usa ExibirUnico, Atualizar, Inserir e ExibirRegistros. Não houve necessidade de ExecutaComando.
- `EBLLMovimentacao`: id_transacao UInt32, codigo_conta Integer, valor Decimal, data_transacao DateTime, observacao String e tipo Byte (1 crédito / 2 débito). O MySQL fornece identidade e timestamp. Não são enviados campos inexistentes de saldo histórico.
- Depósito e saque recebem a conta selecionada e IBLLMovimentacao. Atualizam o objeto e mostram sucesso somente depois do retorno da BLL; exibem as falhas. O formulário pai recarrega conta e extrato ao fechar o diálogo.
- O extrato consulta transacoes por codigo_conta, em ordem de data_transacao e id_transacao. Mostra data, valor com sinal, tipo, observação e saldo atual consultado. A antiga coluna de saldo acumulado foi substituída por observação: a tabela não permite afirmar um saldo histórico partindo de zero para contas preexistentes.
- A seleção sincroniza _conta, _cliente e _enderecoCliente. Sem seleção, os botões de movimentação ficam desabilitados e o extrato é limpo. A edição preserva código e saldo da conta carregada.
- AtualizarCadastro foi adicionado às interfaces e BLLs cadastrais existentes. A edição da conta filtra por codigo_conta e só altera tipo/agencia. A consulta de CPF também foi movida para a BLL de cliente. Conta nova começa com saldo zero.
- Geradores cadastrais passam pelos métodos já existentes em IBLLCadContasBancarias. BLLGeradorIDs não participa mais dos formulários. A impressão usa _dadosConta, corrigindo o acesso à antiga referência não inicializada.
- Debug e Release dos dois projetos agora usam x86, alinhado às dependências existentes. As referências locais em C:\Wineclt\ArquivosSistema foram mantidas e resolvidas no build.

## Legado comentado

Os corpos antigos dos diálogos e de CarregarTransacoes foram mantidos como comentários para comparação. Também foram comentados RealizarDeposito, RealizarSaque, ListaTransacoes e as listas privadas em BLLCadContasBancarias e BLLGeradorIDs, além do membro antigo na interface de contas.

BLLDeposito, BLLSaque, EBLLDeposito, EBLLSaque, EBLLTransacaoBancaria e IPersistenciaMovimentacao foram preservados integralmente como comentários e listados como None no projeto, fora da compilação. A busca final não encontrou chamadores ativos dessas APIs. Listas usadas como resultado de consultas e DataTables de relatórios continuam válidas; não são armazenamento de movimentações.

## Arquivos alterados

- `BLLCadContaBancaria/BLLCadContaBancaria.vbproj`
- `BLLCadContaBancaria/Entidades/EBLLConsultaContaDetalhada.vb`
- `BLLCadContaBancaria/Entidades/EBLLContaBancaria.vb`
- `BLLCadContaBancaria/Entidades/EBLLDeposito.vb`
- `BLLCadContaBancaria/Entidades/EBLLMovimentacao.vb`
- `BLLCadContaBancaria/Entidades/EBLLSaque.vb`
- `BLLCadContaBancaria/Entidades/EBLLTransacaoBancaria.vb`
- `BLLCadContaBancaria/Implementacao/BLLCadCliente.vb`
- `BLLCadContaBancaria/Implementacao/BLLCadContasBancarias.vb`
- `BLLCadContaBancaria/Implementacao/BLLCadEndereco.vb`
- `BLLCadContaBancaria/Implementacao/BLLDeposito.vb`
- `BLLCadContaBancaria/Implementacao/BLLGeradorIDs.vb`
- `BLLCadContaBancaria/Implementacao/BLLMovimentacao.vb`
- `BLLCadContaBancaria/Implementacao/BLLSaque.vb`
- `BLLCadContaBancaria/Interfaces/IBLLCadCliente.vb`
- `BLLCadContaBancaria/Interfaces/IBLLCadContasBancarias.vb`
- `BLLCadContaBancaria/Interfaces/IBLLCadEndereco.vb`
- `BLLCadContaBancaria/Interfaces/IBLLMovimentacao.vb`
- `BLLCadContaBancaria/Interfaces/IPersistenciaMovimentacao.vb`
- `MyBank/CadContaBancaria.vbproj`
- `MyBank/FrmCadastroConta.designer.vb`
- `MyBank/FrmCadastroConta.vb`
- `MyBank/FrmDeposito.vb`
- `MyBank/FrmSaque.vb`

## Validações realizadas

- Rebuild Debug: aprovado, sem erros ou avisos na compilação final.
- Rebuild Release: aprovado, sem erros ou avisos na compilação final.
- 29 verificações executáveis aprovadas com os arquivos reais de BLLMovimentacao, IBLLMovimentacao e entidades, ligados a um CRUD simulado exclusivo de teste. Cobrem entradas inválidas antes do CRUD, destino do crédito, códigos de tipo, saque integral/insuficiente, conta ausente, falhas de atualização/inclusão, consulta vazia/indisponível e ordenação do extrato.
- Verificação estática de todas as fontes VB entregues: sem símbolos ativos do fluxo antigo, sem acesso direto ao CRUD nos formulários e com todos os arquivos Compile Include presentes. Inventário com hashes em inventario.json.
- Os builds usam as DLLs reais instaladas. Os testes simulados não comprovam comportamento do MySQL ou do mapeador de entidades em execução.

## Limitações restantes

1. **Saldo e lançamento são duas gravações separadas**, conforme o padrão simples mantido nesta fase. Não há garantia de atomicidade, rollback ou proteção contra movimentações concorrentes. Se Inserir falhar depois de Atualizar, o saldo pode mudar sem lançamento: a exceção informa isso explicitamente. O teste inclui esse cenário para tornar a limitação verificável. Esta entrega não deve ser interpretada como validação de integridade transacional.
2. Não foram executados depósitos/saques no MySQL real nem uma sessão interativa dos formulários. Persistência após reiniciar, atualização visual, mapeamento dos tipos no banco e impressão ainda exigem homologação com uma base de teste. Nenhum dado ou esquema do banco foi alterado nesta execução.
3. Cadastro e exclusão completos ainda realizam operações separadas em várias tabelas; a geração cadastral via MAX + 1 continua com suas limitações de concorrência. Não foram introduzidas novas técnicas nesta fase.
4. Mantidas as dependências locais, .NET Framework 4.7.2, componentes Ecletica/Globais e Crystal Reports. O ZIP contém fontes e recursos, sem redistribuir DLLs instaladas ou binários gerados.
5. O arquivo antigo `MyBank - Copia.vbproj` foi preservado por fazer parte do material original, mas não integra a solution e contém referências históricas a arquivos ausentes. Abra `CadContaBancaria.sln` para compilar os dois projetos ativos.
6. A quarta coluna do extrato usa a largura original do controle; observações extensas também estão disponíveis como tooltip.

## Roteiro de homologação pendente

Em uma base de teste com a tabela transacoes informada: selecionar duas contas com saldos diferentes; creditar e debitar apenas uma; trocar a seleção e confirmar isolamento; fechar/reabrir o aplicativo e conferir persistência; editar agência/tipo e confirmar saldo inalterado; iniciar novo cadastro e confirmar bloqueio da movimentação; conferir valor com centavos e observações com acentos/apóstrofo; verificar os lançamentos diretamente no banco. Não repetir uma operação que informou gravação parcial sem antes conferir os registros.

Os testes podem ser recompilados com `Validar.ps1`; o script não acessa o banco e usa o compilador VB instalado no Visual Studio.
