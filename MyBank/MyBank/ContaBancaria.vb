Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Text

Public Class ContaBancaria

    Public Property Numero As String
    Public Property Cpf As String
    Public Property Proprietario As String
    Public Property Saldo As Decimal = 0.00

    Public ReadOnly Property ListaTransacoes As List(Of Transacao)
        Get
            Return _listaTransacoes
        End Get
    End Property

    Private _listaTransacoes As New List(Of Transacao)
    Private Shared _accountNumberSeed As UInt64 = 1234567890

    Public Sub New(name As String, cpf As String, saldo_abertura_conta As Decimal)

        Me.Proprietario = name
        Me.Cpf = cpf
        Me.Saldo = saldo_abertura_conta
        Me.Numero = CStr(_accountNumberSeed)

        _accountNumberSeed += _accountNumberSeed ''soma ele com ele mesmo estourando o MaxValue Do Int32
        'accountNumberSeed = accountNumberSeed + 1 ''esse soma 1
        'accountNumberSeed += 1  'esse soma, versão resumida

        'accountNumberSeed++ só existe no C# e é igual a accountNumberSeed +=1
        'No VB accountNumberSeed +=1
    End Sub
    Public Sub RealizarDeposito(quantia As Decimal, note As String)

        Dim transacao As New Transacao(quantia, "Credito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Me.Saldo += quantia

    End Sub

    Public Sub RealizarSaque(quantia As Decimal, tipo As String)

        Dim transacao As New Transacao(quantia, "Debito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Me.Saldo -= quantia

    End Sub

End Class
