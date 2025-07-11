Public Interface IBLLEndereco

    Function CarregarEnderecoCliente(codigoCliente As ULong) As EBLLEnderecoCliente
    Function InserirDadosEndereco(endereco As EBLLEnderecoCliente)
    Sub ExcluirEndereco(ByRef conta As EBLLConta, ByRef endereco As EBLLEnderecoCliente)

End Interface