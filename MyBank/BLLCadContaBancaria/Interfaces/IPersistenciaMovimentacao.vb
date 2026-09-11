' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
' Option Strict On
' 
' Public Interface IPersistenciaMovimentacao
'     ' Deve bloquear a conta e gravar saldo + movimento na mesma transacao.
'     ' Retorna somente depois da confirmacao; qualquer falha deve ser propagada.
'     Function Registrar(codigoConta As UInt32, valor As Decimal,
'                        credito As Boolean, observacao As String) As Decimal
'     Function ObterExtrato(codigoConta As UInt32) As List(Of EBLLMovimentacao)
' End Interface
