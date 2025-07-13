Public Interface IBLLCliente

    Function CarregarCliente(codigoCliente As ULong) As EBLLCliente
    Function InserirDadosCliente(cliente As EBLLCliente)
    Sub ExcluirCliente(ByRef conta As EBLLCadContaBancaria, ByRef cliente As EBLLCliente)

End Interface
