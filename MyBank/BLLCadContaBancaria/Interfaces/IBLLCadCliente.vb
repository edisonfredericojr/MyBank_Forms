Public Interface IBLLCadCliente

    Function CarregarCliente(codigoCliente As ULong) As EBLLCliente
    Function InserirDadosCliente(cliente As EBLLCliente)
    Sub ExcluirCliente(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente)

    'O QUE E INTERFACE? :  CONTRATO / PROTOCOLO

End Interface
