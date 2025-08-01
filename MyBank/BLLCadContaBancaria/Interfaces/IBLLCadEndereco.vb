Public Interface IBLLCadEndereco

    Function CarregarEnderecoCliente(codigoCliente As ULong) As EBLLEnderecoCliente
    Function InserirDadosEndereco(endereco As EBLLEnderecoCliente)
    Sub ExcluirEndereco(ByRef conta As EBLLContaBancaria, ByRef endereco As EBLLEnderecoCliente)

End Interface