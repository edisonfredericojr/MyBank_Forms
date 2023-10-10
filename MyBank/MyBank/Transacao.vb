Public Class Transacao

    Public Property Valor As Decimal
    Public Property Data As DateTime
    Public Property Obs As String
    Public Property Tipo As String

    'Public Sub New(valor As Decimal, data As DateTime, obs As String)
    Public Sub New(valor As Decimal, tipo As String, v As String)

        Me.Valor = valor
        Me.Tipo = tipo
        'Me.Data = Data
        'Me.Obs = Obs

    End Sub

    Public Enum TipoTransacao

        Credito = 1
        Debito = 2

    End Enum

End Class
