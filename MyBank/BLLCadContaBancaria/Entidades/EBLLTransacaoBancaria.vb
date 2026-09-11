Public Class EBLLTransacaoBancaria

    Public Property id_transacao As UInt32 = 0
    Public Property codigo_cliente As UInt32 = 0
    Public Property valor As Decimal
    Public Property data_transacao As DateTime
    Public Property obs As String
    Public Property tipo As String

    'Public Sub New(valor As Decimal, data As DateTime, obs As String)
    'Public Sub New(valor As Decimal, tipo As String, obs As String)

    '    Me.Valor = valor
    '    Me.Tipo = tipo
    '    Me.Obs = obs
    '    'Me.Data = Data
    '    'Me.Obs = Obs

    'End Sub

    'Public Enum TipoTransacao

    '    Credito = 1
    '    Debito = 2

    'End Enum

End Class
