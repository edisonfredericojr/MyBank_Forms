Imports System

Public Class LogicaContaBancaria

    Public Property NumeroContaBancaria As String
    Private _codigoReferenciaAtual As String

    Public ReadOnly Property ListaTransacoes As List(Of Transacao)
        Get
            Return _listaTransacoes
        End Get
    End Property

    Private _listaTransacoes As New List(Of Transacao)
    Private Shared _accountNumberSeed As New Random()

    Public Sub New()

        'Me.NumeroContaBancaria = CStr(_accountNumberSeed)
        '_accountNumberSeed += 1
        Dim geraNumero As Integer = _accountNumberSeed.Next(10000000, 999999999)
        Me.NumeroContaBancaria = geraNumero.ToString

    End Sub

    Private Shared _codigoCliente As Integer = 0
    Private Shared _codigoEndereco As Integer = 0
    Private Shared _codigoConta As Integer = 0

    Public Function GerarCodigoCliente() As String
        _codigoCliente += 1
        Return _codigoCliente.ToString()
    End Function

    Public Function GerarCodigoEndereco() As String
        _codigoEndereco += 1
        Return _codigoEndereco.ToString()
    End Function

    Public Function GerarCodigoConta() As String
        _codigoConta += 1
        Return _codigoConta.ToString()
    End Function

    Public Sub RealizarDeposito(quantia As Decimal, note As String)

        Dim transacao As New Transacao(quantia, "Credito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New Contas
        _saldoConta.Saldo += quantia

    End Sub

    Public Sub RealizarSaque(quantia As Decimal, tipo As String)

        Dim transacao As New Transacao(quantia, "Debito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New Contas
        _saldoConta.Saldo -= quantia

    End Sub

End Class

