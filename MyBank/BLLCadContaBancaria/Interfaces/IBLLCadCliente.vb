Public Interface IBLLCadCliente

    Function CarregarCliente(codigoCliente As ULong) As EBLLCliente
    Function InserirDadosCliente(cliente As EBLLCliente)
    Sub ExcluirCliente(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente)

    'O QUE E INTERFACE? :  CONTRATO / PROTOCOLO

    Sub AtualizarCadastro(dados As EBLLCliente)
    Function CarregarPorCpf(cpf As String) As EBLLCliente
End Interface
