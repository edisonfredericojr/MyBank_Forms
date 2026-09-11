Option Strict On

Public Class EBLLMovimentacao
    ' Nomes e tipos correspondem à tabela transacoes.
    Public Property id_transacao As UInt32
    Public Property codigo_conta As Integer
    Public Property valor As Decimal
    Public Property data_transacao As DateTime
    Public Property observacao As String = String.Empty
    Public Property tipo As Byte

    Public Enum TipoMovimentacao As Byte
        Credito = 1
        Debito = 2
    End Enum
End Class
