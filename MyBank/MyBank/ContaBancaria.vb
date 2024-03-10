Public Class ContaBancaria

    'Variaveis dados pessoais
    Public Property CpfCnpj As String = String.Empty
    Public Property Proprietario As String = String.Empty
    Public Property Email As String = String.Empty
    Public Property Telefone As String = String.Empty
    Public Property Celular As String = String.Empty
    Public Property Foto As String = String.Empty

    'Variaveis de endereço
    Public Property Cep As String = String.Empty
    Public Property Endereco As String = String.Empty
    Public Property Numero As String = String.Empty
    Public Property Complemento As String = String.Empty
    Public Property Referencia As String = String.Empty
    Public Property Bairro As String = String.Empty
    Public Property Cidade As String = String.Empty
    Public Property Estado As String = String.Empty

    'Variaveis da conta bancária
    Public Property NumeroConta As String = String.Empty
    Public Property TipoConta As String = String.Empty
    Public Property TipoCliente As String = String.Empty
    Public Property Agencia As String = String.Empty
    Public Property Saldo As Decimal = 0.00

End Class
