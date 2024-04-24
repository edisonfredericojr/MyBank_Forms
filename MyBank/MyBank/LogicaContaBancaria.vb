Imports System

Public Class LogicaContaBancaria

    Public Property NumeroContaBancaria As String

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
    Public Sub RealizarDeposito(quantia As Decimal, note As String)

        Dim transacao As New Transacao(quantia, "Credito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New ContaBancaria
        _saldoConta.Saldo += quantia

    End Sub

    Public Sub RealizarSaque(quantia As Decimal, tipo As String)

        Dim transacao As New Transacao(quantia, "Debito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New ContaBancaria
        _saldoConta.Saldo -= quantia

    End Sub

End Class

