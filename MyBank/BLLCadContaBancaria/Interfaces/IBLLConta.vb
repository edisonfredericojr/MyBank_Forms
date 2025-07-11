
Public Interface IBLLConta

    Function CarregarNumeroConta(numeroConta As String) As EBLLConta
    Function ObterDadosContasBancarias() As List(Of EBLLContaBancaria)
    Function ObterNumeroConta(numeroConta As String) As EBLLConta
    Function Imprimir(ordenar_por As String) As Object
    Function InserirDadosContaBancaria(conta As EBLLConta)
    Sub ExcluirConta(ByRef conta As EBLLConta)

End Interface
