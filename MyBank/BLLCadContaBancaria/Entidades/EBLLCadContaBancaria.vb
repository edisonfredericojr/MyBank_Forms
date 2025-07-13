Public Class EBLLCadContaBancaria

    'Parametros da conta bancária

    Public Property codigo_conta As UInt32 = 0
    Public Property codigo_cliente As UInt32 = 0
    Public Property numero As String
    Public Property tipo As String = String.Empty
    'Public Property TipoCliente As String = String.Empty
    Public Property agencia As String = String.Empty
    Public Property saldo As Decimal = 0.00

End Class
