Imports System
Imports System.Text

Public Class LogicaContaBancaria

    Public Property NumeroContaBancaria As String
    Private _codigoReferenciaAtual As String
    Dim _crud As ICrudGenerico = New CrudGenerico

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

        Dim sql As New StringBuilder()
        sql.AppendFormat("SELECT MAX(codigo_cliente) FROM clientes")

        Dim row_clientes As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

        If row_clientes IsNot Nothing AndAlso Not IsDBNull(row_clientes(0)) Then
            Return (CInt(row_clientes(0)) + 1).ToString() ' Gera código sequencial
        End If

        Return "1" ' Início da sequência se não houver registros

        '_codigoCliente += 1
        'Return _codigoCliente.ToString()

    End Function

    Public Function GerarCodigoEndereco() As String

        Dim sql As New StringBuilder()
        sql.Append("SELECT MAX(codigo_endereco) FROM enderecos_clientes")

        Dim row_endereco As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

        If row_endereco IsNot Nothing AndAlso Not IsDBNull(row_endereco(0)) Then
            Return (CInt(row_endereco(0)) + 1).ToString() ' Gera código sequencial
        End If

        Return "1" ' Início da sequência se não houver registros

        '_codigoEndereco += 1
        'Return _codigoEndereco.ToString()

    End Function

    Public Function GerarCodigoConta() As String

        Dim sql As New StringBuilder()
        sql.Append("SELECT MAX(codigo_conta) FROM contas_bancarias")

        Dim row_contas As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

        If row_contas IsNot Nothing AndAlso Not IsDBNull(row_contas(0)) Then
            Return (CInt(row_contas(0)) + 1).ToString() ' Gera código sequencial
        End If

        Return "1" ' Início da sequência se não houver registros

        '_codigoConta += 1
        'Return _codigoConta.ToString()

    End Function

    Public Sub RealizarDeposito(quantia As Decimal, note As String)

        Dim transacao As New Transacao(quantia, "Credito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New Conta
        _saldoConta.Saldo += quantia

    End Sub

    Public Sub RealizarSaque(quantia As Decimal, tipo As String)

        Dim transacao As New Transacao(quantia, "Debito", "")
        transacao.Data = Date.Now

        'Adiciona a transação à lista de transações
        _listaTransacoes.Add(transacao)

        Dim _saldoConta As New Conta
        _saldoConta.Saldo -= quantia

    End Sub

End Class

