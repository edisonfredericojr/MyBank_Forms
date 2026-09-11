Option Strict On

Public Interface IBLLMovimentacao
    Function Creditar(codigoConta As Integer, valor As Decimal, observacao As String) As Decimal
    Function Debitar(codigoConta As Integer, valor As Decimal, observacao As String) As Decimal
    Function ObterExtrato(codigoConta As Integer) As List(Of EBLLMovimentacao)
End Interface
