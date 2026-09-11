
Public Interface IBLLCadContasBancarias

    Function CarregarNumeroConta(numeroConta As String) As EBLLContaBancaria
    Function ObterDadosContasBancarias() As List(Of EBLLConsultaContaDetalhada)
    Function ObterNumeroConta(numeroConta As String) As EBLLContaBancaria
    Function Imprimir(ordenar_por As String) As Object
    Function InserirDadosContaBancaria(conta As EBLLContaBancaria)
    Sub ExcluirConta(ByRef conta As EBLLContaBancaria)
    Function ListarNumerosContas() As List(Of String)
    ' Legado em memória, substituído pelo extrato persistido.
    'ReadOnly Property ListaTransacoes As List(Of EBLLTransacaoBancaria)
    Function ObterCodigoClientePorNumeroConta(numeroConta As String) As ULong
    Function GerarNumeroContaBancaria() As String
    Function GerarCodigoCliente() As String
    Function GerarCodigoEndereco() As String
    Function GerarCodigoConta() As String

    Sub AtualizarCadastro(dados As EBLLContaBancaria)
End Interface
