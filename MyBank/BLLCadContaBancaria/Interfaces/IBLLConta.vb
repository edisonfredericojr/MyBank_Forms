
Public Interface IBLLConta

    Function CarregarNumeroConta(numeroConta As String) As EBLLCadContaBancaria
    Function ObterDadosContasBancarias() As List(Of EBLLContaBancaria)
    Function ObterNumeroConta(numeroConta As String) As EBLLCadContaBancaria
    Function Imprimir(ordenar_por As String) As Object
    Function InserirDadosContaBancaria(conta As EBLLCadContaBancaria)
    Sub ExcluirConta(ByRef conta As EBLLCadContaBancaria)

End Interface
