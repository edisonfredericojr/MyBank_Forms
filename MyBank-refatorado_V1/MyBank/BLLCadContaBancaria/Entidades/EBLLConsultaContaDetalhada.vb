Public Class EBLLConsultaContaDetalhada
    Inherits EBLLCliente

    ' Propriedades da conta bancária
    Public Property codigo_conta As Integer = 0
    Public Property numero As String = String.Empty
    Public Property tipo As String = String.Empty
    Public Property agencia As String = String.Empty
    Public Property saldo As Decimal = 0.00

    ' Propriedades do endereço
    Public Property codigo_endereco As UInt32 = 0
    Public Property cep As String = String.Empty
    Public Property endereco As String = String.Empty
    Public Property numero_endereco As String = String.Empty
    Public Property complemento As String = String.Empty
    Public Property referencia As String = String.Empty
    Public Property bairro As String = String.Empty
    Public Property cidade As String = String.Empty
    Public Property estado As String = String.Empty

End Class
