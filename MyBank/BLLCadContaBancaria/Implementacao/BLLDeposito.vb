' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
' Imports Globais
' Imports EcleticaBox
' 
' Public Class BLLDeposito
' 
'     Private _listaTransacoes As New List(Of EBLLTransacaoBancaria)
' 
'     Public Sub RealizarDeposito(quantia As Decimal, note As String)
' 
'         Try
' 
'             Dim transacao As New EBLLTransacaoBancaria(quantia, "Credito", "")
'             transacao.Data = Date.Now
' 
'             'Adiciona a transação à lista de transações
'             _listaTransacoes.Add(transacao)
' 
'             Dim _saldoConta As New EBLLContaBancaria
'             _saldoConta.saldo += quantia
' 
'         Catch ex As Exception
' 
'             Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
'             EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
' 
'         End Try
' 
'     End Sub
' 
' End Class
