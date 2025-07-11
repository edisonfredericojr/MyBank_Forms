Imports System
Imports System.Text
Imports Globais
Imports EcleticaBox

Public Class BLLContaBancaria

    Public Property NumeroContaBancaria As String
    Private _codigoReferenciaAtual As String
    Dim _crud As ICrudGenerico = New CrudGenerico

    'Public ReadOnly Property ListaTransacoes As List(Of Transacao)
    '    Get
    '        Return _listaTransacoes
    '    End Get
    'End Property

    'Private _listaTransacoes As New List(Of Transacao)
    Private Shared _accountNumberSeed As New Random()
    Private Shared _codigoCliente As Integer = 0
    Private Shared _codigoEndereco As Integer = 0
    Private Shared _codigoConta As Integer = 0

    'Public Sub New()

    'End Sub

    Private Function GerarNumeroContaBancaria() As String

        Try

            'Me.NumeroContaBancaria = CStr(_accountNumberSeed)
            '_accountNumberSeed += 1
            Dim geraNumero As Integer = _accountNumberSeed.Next(10000000, 999999999)
            Me.NumeroContaBancaria = geraNumero.ToString

            Return Me.NumeroContaBancaria

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return String.Empty

        End Try

    End Function

    Private Function GerarCodigoCliente() As String

        Try

            Dim sql As New StringBuilder()
            sql.AppendFormat("SELECT MAX(codigo_cliente) FROM clientes")

            Dim entradas As New Dictionary(Of String, Object)

            Dim row_clientes As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

            If row_clientes IsNot Nothing AndAlso Not IsDBNull(row_clientes(0)) Then
                Return (CInt(row_clientes(0)) + 1).ToString() ' Gera código sequencial
            End If

            Return "1" ' Início da sequência se não houver registros

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

        '_codigoCliente += 1
        'Return _codigoCliente.ToString()

    End Function

    Private Function GerarCodigoEndereco() As String

        Try

            Dim sql As New StringBuilder()
            sql.Append("SELECT MAX(codigo_endereco) FROM enderecos_clientes")

            Dim row_endereco As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

            If row_endereco IsNot Nothing AndAlso Not IsDBNull(row_endereco(0)) Then
                Return (CInt(row_endereco(0)) + 1).ToString() ' Gera código sequencial
            End If

            Return "1"

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

        '_codigoEndereco += 1
        'Return _codigoEndereco.ToString()

    End Function

    Private Function GerarCodigoConta() As String

        Try

            Dim sql As New StringBuilder()
            sql.Append("SELECT MAX(codigo_conta) FROM contas_bancarias")

            Dim row_contas As DataRow = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, False, True)

            If row_contas IsNot Nothing AndAlso Not IsDBNull(row_contas(0)) Then
                Return (CInt(row_contas(0)) + 1).ToString() ' Gera código sequencial
            End If

            Return "1"

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

        '_codigoConta += 1
        'Return _codigoConta.ToString()

    End Function

    'Public Sub RealizarDeposito(quantia As Decimal, note As String)

    '    Try

    '        Dim transacao As New Transacao(quantia, "Credito", "")
    '        transacao.Data = Date.Now

    '        'Adiciona a transação à lista de transações
    '        _listaTransacoes.Add(transacao)

    '        Dim _saldoConta As New EBLLConta
    '        _saldoConta.saldo += quantia

    '    Catch ex As Exception

    '        Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
    '        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

    '    End Try

    'End Sub

    'Public Sub RealizarSaque(quantia As Decimal, tipo As String)

    '    Try

    '        Dim transacao As New Transacao(quantia, "Debito", "")
    '        transacao.Data = Date.Now

    '        'Adiciona a transação à lista de transações
    '        _listaTransacoes.Add(transacao)

    '        Dim _saldoConta As New EBLLConta
    '        _saldoConta.saldo -= quantia

    '    Catch ex As Exception

    '        Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
    '        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

    '    End Try

    'End Sub

    Friend Function ObterCodigoConta()
        Return GerarCodigoConta()
    End Function

    Friend Function ObterCodigoCliente()
        Return GerarCodigoCliente()
    End Function

    Friend Function ObterCodigoEndereco()
        Return GerarCodigoEndereco()
    End Function

    Friend Function ObterNumeroContaBancaria()
        Return GerarNumeroContaBancaria()
    End Function

End Class

