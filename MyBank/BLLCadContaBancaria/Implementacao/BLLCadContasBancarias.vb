Imports System.Text
Imports EcleticaBox
Imports Globais
Imports BLL.Implementacao

Public Class BLLCadContasBancarias

    Implements IBLLCadContasBancarias

    Dim _crud As ICrudGenerico = New CrudGenerico
    ReadOnly _geraDados As New BLLGeradorIDs

    Public Property NumeroContaBancaria As String
    Private _codigoReferenciaAtual As String

' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     Private _listaDepositos As New List(Of EBLLTransacaoBancaria)
' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     Private _listaSaques As New List(Of EBLLSaque)
    Private Shared _accountNumberSeed As New Random()
    Private Shared _codigoCliente As Integer = 0
    Private Shared _codigoEndereco As Integer = 0
    Private Shared _codigoConta As Integer = 0

' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     ReadOnly Property ListaTransacoes As List(Of EBLLTransacaoBancaria) Implements IBLLCadContasBancarias.ListaTransacoes
'         Get
'             Return _listaDepositos
'         End Get
'     End Property


    Private Function ObterDadosContasBancarias() As List(Of EBLLConsultaContaDetalhada) Implements IBLLCadContasBancarias.ObterDadosContasBancarias

        Try

            Dim sql As New StringBuilder()

            sql.AppendFormat("SELECT ")
            sql.AppendFormat("cb.codigo_conta, cb.numero, cb.tipo, cb.agencia, cb.saldo, ")
            sql.AppendFormat("cl.codigo_cliente, cl.cpf_cnpj, cl.nome, cl.email, cl.telefone, cl.celular, cl.foto, cl.tipo_cliente, cl.categoria, ")
            sql.AppendFormat("ec.codigo_endereco, ec.cep, ec.endereco, ec.numero AS numero_endereco, ec.complemento, ec.referencia, ec.bairro, ec.cidade, ec.estado ")
            sql.AppendFormat("FROM contas_bancarias cb ")
            sql.AppendFormat("INNER JOIN clientes cl ON cb.codigo_cliente = cl.codigo_cliente ")
            sql.AppendFormat("INNER JOIN enderecos_clientes ec ON cl.codigo_cliente = ec.codigo_cliente")

            Return _crud.ExibirRegistros(Of EBLLConsultaContaDetalhada)(sql.ToString(), Tipo_Banco.Generico)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Throw

        End Try

    End Function

    Private Function CarregarNumeroConta(numeroConta As String) As EBLLContaBancaria Implements IBLLCadContasBancarias.CarregarNumeroConta

        Try

            Dim sql As New StringBuilder()

            sql.AppendFormat("SELECT * ")
            sql.AppendFormat("FROM contas_bancarias ")
            sql.AppendFormat("WHERE numero = '{0}'", numeroConta)
            Dim conta As EBLLContaBancaria = _crud.ExibirUnico(Of EBLLContaBancaria)(sql.ToString(), Tipo_Banco.Generico)

            Return conta

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    'Public Function ExibirNumeroConta(numeroConta As String) As EBLLContaBancaria

    '    Return CarregarNumeroConta(numeroConta)

    'End Function

    Private Function ObterNumeroConta(numeroConta As String) As EBLLContaBancaria Implements IBLLCadContasBancarias.ObterNumeroConta

        Try

            Return CarregarNumeroConta(numeroConta)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Throw

        End Try

    End Function

    Private Sub ExcluirConta(ByRef conta As EBLLContaBancaria) Implements IBLLCadContasBancarias.ExcluirConta

        Dim entradas As New Dictionary(Of String, Object)
        Dim condicoes As New CrudGenerico.Filtro

        entradas.Add("codigo_cliente", conta.codigo_cliente)
        condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente)

        _crud.Deletar("contas_bancarias", Tipo_Banco.Generico, condicoes)
        entradas.Clear()
        condicoes.Clear()

    End Sub

    'Public Sub ExcluirDadosConta(ByRef conta As EBLLContaBancaria)

    '    ExcluirConta(conta)

    'End Sub

    Private Function InserirDadosContaBancaria(conta As EBLLContaBancaria) Implements IBLLCadContasBancarias.InserirDadosContaBancaria

        Try

            Dim entradas As New Dictionary(Of String, Object)

            entradas.Add("codigo_cliente", conta.codigo_cliente)
            entradas.Add("codigo_conta", conta.codigo_conta)
            entradas.Add("numero", conta.numero)
            entradas.Add("tipo", conta.tipo)
            entradas.Add("agencia", conta.agencia)
            ' Toda conta nasce com saldo zero; créditos usam IBLLMovimentacao.
            entradas.Add("saldo", 0D)

            If Not CBool(_crud.Inserir(entradas, "contas_bancarias", Tipo_Banco.Generico)) Then Return False

            Return True

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

    End Function

    'Public Sub GravarDadosContaBancaria(conta As EBLLContaBancaria)

    '    InserirDadosContaBancaria(conta)

    'End Sub

    Public Function ListarNumerosContas() As List(Of String) Implements IBLLCadContasBancarias.ListarNumerosContas

        Try

            Dim sql As New StringBuilder()
            sql.AppendLine("SELECT DISTINCT numero FROM contas_bancarias")

            Dim lstContas = _crud.ExibirRegistros(Of EBLLContaBancaria)(sql.ToString(), Tipo_Banco.Generico)

            ' Extrai apenas o número das contas para uma lista de string
            Dim numeros As New List(Of String)

            For Each conta In lstContas
                numeros.Add(conta.numero)
            Next

            Return numeros

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Throw

        End Try

    End Function

    Public Function ObterCodigoClientePorNumeroConta(numeroConta As String) As ULong Implements IBLLCadContasBancarias.ObterCodigoClientePorNumeroConta

        Try

            Dim sql As New StringBuilder()
            sql.AppendLine("SELECT codigo_cliente FROM contas_bancarias WHERE numero = '" & numeroConta & "'")

            Dim conta = _crud.ExibirUnico(Of EBLLContaBancaria)(sql.ToString(), Tipo_Banco.Generico)

            If conta IsNot Nothing Then
                Return conta.codigo_cliente
            Else
                Return 0
            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Return 0

        End Try
    End Function

    '----------------------------------------------------------------------------------

    Private Function GerarNumeroContaBancaria() As String Implements IBLLCadContasBancarias.GerarNumeroContaBancaria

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

    Private Function GerarCodigoCliente() As String Implements IBLLCadContasBancarias.GerarCodigoCliente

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

    Private Function GerarCodigoEndereco() As String Implements IBLLCadContasBancarias.GerarCodigoEndereco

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

    Private Function GerarCodigoConta() As String Implements IBLLCadContasBancarias.GerarCodigoConta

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

' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     Public Sub RealizarDeposito(quantia As Decimal, note As String)
' 
'         Try
' 
'             Dim transacao As New EBLLTransacaoBancaria(quantia, "Credito", "")
'             transacao.Data = Date.Now
' 
'             'Adiciona a transação à lista de transações
'             _listaDepositos.Add(transacao)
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


' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     Public Sub RealizarSaque(quantia As Decimal, tipo As String, obs As String)
' 
'         Try
' 
'             Dim transacao As New EBLLSaque(quantia, "Debito")
'             transacao.Data = Date.Now
' 
'             'Adiciona a transação à lista de transações
'             _listaSaques.Add(transacao)
' 
'             Dim _saldoConta As New EBLLContaBancaria
'             _saldoConta.saldo -= quantia
' 
'         Catch ex As Exception
' 
'             Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
'             EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
' 
'         End Try
' 
'     End Sub


    'Public Function ObterCodigoConta()
    '    Return GerarCodigoConta()
    'End Function

    'Public Function ObterCodigoCliente()
    '    Return GerarCodigoCliente()
    'End Function

    'Public Function ObterCodigoEndereco()
    '    Return GerarCodigoEndereco()
    'End Function

    'Public Function ObterNumeroContaBancaria()
    '    Return GerarNumeroContaBancaria()
    'End Function

    '-------------------------------------------------------------------------------

    'Private Function ObterTodasContas() As List(Of EBLLConta)

    '    Try

    '        Dim sql As New StringBuilder()

    '        sql.AppendFormat("SELECT * FROM contas_bancarias ")

    '        Return _crud.ExibirRegistros(Of EBLLConta)(sql.ToString(), Tipo_Banco.Generico)

    '    Catch ex As Exception
    '        Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
    '        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
    '    End Try

    'End Function

    'Private Function ObterTodosClientes() As List(Of EBLLCliente)

    '    Try

    '        Dim sql As New StringBuilder()

    '        sql.AppendFormat("SELECT * FROM clientes ")

    '        Return _crud.ExibirRegistros(Of EBLLCliente)(sql.ToString(), Tipo_Banco.Generico)

    '    Catch ex As Exception
    '        Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
    '        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
    '    End Try

    'End Function

    'Private Function ObterTodosEnderecos() As List(Of EBLLEnderecoCliente)

    '    Try

    '        Dim sql As New StringBuilder()

    '        sql.AppendFormat("SELECT * FROM enderecos_clientes ")

    '        Return _crud.ExibirRegistros(Of EBLLEnderecoCliente)(sql.ToString(), Tipo_Banco.Generico)

    '    Catch ex As Exception
    '        Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
    '        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
    '    End Try

    'End Function

    Public Function Imprimir(ordenar_por As String) As Object Implements IBLLCadContasBancarias.Imprimir

        Try

            Dim estruturaDadosContas As New BLLEstruturaDataTable()
            Dim dt_contas As DataTable = estruturaDadosContas.ObterDataTableDadosContasBancarias
            dt_contas.TableName = "contas_bancarias"

            Dim lst_contas = ObterDadosContasBancarias()

            For Each conta In lst_contas

                Dim row As DataRow = dt_contas.NewRow()

                ' Propriedades da conta bancária
                row("codigo_conta") = conta.codigo_conta
                row("numero") = conta.numero
                row("tipo") = conta.tipo
                row("agencia") = conta.agencia
                row("saldo") = conta.saldo

                ' Propriedades do cliente (herdadas de EBLLCliente)
                row("codigo_cliente") = conta.codigo_cliente
                row("cpf_cnpj") = conta.cpf_cnpj
                row("nome") = conta.nome
                row("email") = conta.email
                row("telefone") = conta.telefone
                row("celular") = conta.celular
                row("foto") = conta.foto
                row("tipo_cliente") = conta.tipo_cliente
                row("categoria") = conta.categoria

                ' Propriedades do endereço
                row("codigo_endereco") = conta.codigo_endereco
                row("cep") = conta.cep
                row("endereco") = conta.endereco
                row("numero_endereco") = conta.numero_endereco
                row("complemento") = conta.complemento
                row("referencia") = conta.referencia
                row("bairro") = conta.bairro
                row("cidade") = conta.cidade
                row("estado") = conta.estado

                dt_contas.Rows.Add(row)

            Next

            If dt_contas Is Nothing OrElse dt_contas.Rows.Count = 0I Then Return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados)

            'Dim estruturaDadosClientes As New BLLEstruturaDataTable()
            'Dim dt_clientes As DataTable = estruturaDadosClientes.ObterDataTableClientes
            'dt_clientes.TableName = "clientes"

            'Dim lst_clientes = ObterTodosClientes()

            'For Each cliente In lst_clientes

            '    Dim row As DataRow = dt_clientes.NewRow()
            '    row("codigo_cliente") = cliente.codigo_cliente
            '    row("cpf_cnpj") = cliente.cpf_cnpj
            '    row("nome") = cliente.nome
            '    row("email") = cliente.email
            '    row("telefone") = cliente.telefone
            '    row("celular") = cliente.celular
            '    row("foto") = cliente.foto
            '    row("tipo_cliente") = cliente.tipo_cliente
            '    row("categoria") = cliente.categoria

            '    dt_clientes.Rows.Add(row)

            'Next

            'If dt_clientes Is Nothing OrElse dt_contas.Rows.Count = 0I Then Return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados)

            'Dim estruturaDadosEnderecos As New BLLEstruturaDataTable()
            'Dim dt_enderecos As DataTable = estruturaDadosClientes.ObterDataTableEnderecos
            'dt_enderecos.TableName = "enderecos"

            'Dim lst_enderecos = ObterTodosEnderecos()

            'For Each endereco In lst_enderecos

            '    Dim row As DataRow = dt_enderecos.NewRow()
            '    row("codigo_endereco") = endereco.codigo_endereco
            '    row("codigo_cliente") = endereco.codigo_cliente
            '    row("cep") = endereco.cep
            '    row("endereco") = endereco.endereco
            '    row("numero") = endereco.numero
            '    row("complemento") = endereco.complemento
            '    row("referencia") = endereco.referencia
            '    row("bairro") = endereco.bairro
            '    row("cidade") = endereco.cidade
            '    row("estado") = endereco.estado

            '    dt_enderecos.Rows.Add(row)

            'Next

            'If dt_enderecos Is Nothing OrElse dt_contas.Rows.Count = 0I Then Return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados)

            Dim objImpressao As New BLLImpressao
            Dim objParams As New BLLParametrosImpressao
            objParams.NomeRelatorio = "CadContasBancarias.rpt"
            objParams.Fontes = New ArrayList({"contas_bancarias"})
            objParams.TabelasTemporarias.Add(dt_contas)
            'objParams.TabelasTemporarias.Add(dt_clientes)
            'objParams.TabelasTemporarias.Add(dt_enderecos)

            Return objImpressao.ImprimirRelatorio(objParams)

            Return True

        Catch ex As Exception
            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False
        End Try

    End Function

    'Friend Function EmitirImpressao()

    '    Return Imprimir("codigo_cliente")

    'End Function

    ' Atualiza apenas os campos cadastrais; saldo não pertence a este método.
    Private Sub AtualizarCadastro(dados As EBLLContaBancaria) Implements IBLLCadContasBancarias.AtualizarCadastro
        If dados Is Nothing OrElse dados.codigo_conta <= 0 Then Throw New ArgumentException("Cadastro não selecionado.")
        Dim entradas As New Dictionary(Of String, Object) From {
            {"tipo", dados.tipo},
            {"agencia", dados.agencia}
        }
        Dim condicoes As New CrudGenerico.Filtro
        condicoes.AddCondicao("codigo_conta = {0}", dados.codigo_conta)
        If Not _crud.Atualizar(entradas, "contas_bancarias", Tipo_Banco.Generico, condicoes) Then
            Throw New InvalidOperationException("Não foi possível atualizar o cadastro: contas_bancarias.")
        End If
    End Sub

End Class
