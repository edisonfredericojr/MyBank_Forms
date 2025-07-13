Imports System.Text
Imports EcleticaBox
Imports Globais
Imports BLL.Implementacao

Public Class BLLCadContasBancarias

    Implements IBLLConta

    Dim _crud As ICrudGenerico = New CrudGenerico
    ReadOnly _geraDados As New BLLLogicaContaBancaria

    Private Function ObterDadosContasBancarias() As List(Of EBLLContaBancaria) Implements IBLLConta.ObterDadosContasBancarias

        Try

            Dim sql As New StringBuilder()

            sql.AppendFormat("SELECT ")
            sql.AppendFormat("cb.codigo_conta, cb.numero, cb.tipo, cb.agencia, cb.saldo, ")
            sql.AppendFormat("cl.codigo_cliente, cl.cpf_cnpj, cl.nome, cl.email, cl.telefone, cl.celular, cl.foto, cl.tipo_cliente, cl.categoria, ")
            sql.AppendFormat("ec.codigo_endereco, ec.cep, ec.endereco, ec.numero AS numero_endereco, ec.complemento, ec.referencia, ec.bairro, ec.cidade, ec.estado ")
            sql.AppendFormat("FROM contas_bancarias cb ")
            sql.AppendFormat("INNER JOIN clientes cl ON cb.codigo_cliente = cl.codigo_cliente ")
            sql.AppendFormat("INNER JOIN enderecos_clientes ec ON cl.codigo_cliente = ec.codigo_cliente")

            Return _crud.ExibirRegistros(Of EBLLContaBancaria)(sql.ToString(), Tipo_Banco.Generico)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Function

    Private Function CarregarNumeroConta(numeroConta As String) As EBLLCadContaBancaria Implements IBLLConta.CarregarNumeroConta

        Try

            Dim sql As New StringBuilder()

            sql.AppendFormat("SELECT * ")
            sql.AppendFormat("FROM contas_bancarias ")
            sql.AppendFormat("WHERE numero = '{0}'", numeroConta)
            Dim conta As EBLLCadContaBancaria = _crud.ExibirUnico(Of EBLLCadContaBancaria)(sql.ToString(), Tipo_Banco.Generico)

            Return conta

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    Public Function ExibirNumeroConta(numeroConta As String) As EBLLCadContaBancaria

        Return CarregarNumeroConta(numeroConta)

    End Function

    Private Function ObterNumeroConta(numeroConta As String) As EBLLCadContaBancaria Implements IBLLConta.ObterNumeroConta

        Try

            Dim conta As EBLLCadContaBancaria = Nothing

            If CarregarNumeroConta(numeroConta.ToString) IsNot Nothing Then
                Return conta
            Else
                Return Nothing
            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Function

    Private Sub ExcluirConta(ByRef conta As EBLLCadContaBancaria) Implements IBLLConta.ExcluirConta

        Dim entradas As New Dictionary(Of String, Object)
        Dim condicoes As New CrudGenerico.Filtro

        entradas.Add("codigo_cliente", conta.codigo_cliente)
        condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente)

        _crud.Deletar("contas_bancarias", Tipo_Banco.Generico, condicoes)
        entradas.Clear()
        condicoes.Clear()

    End Sub

    Public Sub ExcluirDadosConta(ByRef conta As EBLLCadContaBancaria)

        ExcluirConta(conta)

    End Sub

    Private Function InserirDadosContaBancaria(conta As EBLLCadContaBancaria) Implements IBLLConta.InserirDadosContaBancaria

        Try

            Dim entradas As New Dictionary(Of String, Object)

            entradas.Add("codigo_cliente", conta.codigo_cliente)
            entradas.Add("codigo_conta", conta.codigo_conta)
            entradas.Add("numero", conta.numero)
            entradas.Add("tipo", conta.tipo)
            entradas.Add("agencia", conta.agencia)
            entradas.Add("saldo", conta.saldo)

            _crud.Inserir(entradas, "contas_bancarias", Tipo_Banco.Generico)

            Return True

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

    End Function

    Public Sub GravarDadosContaBancaria(conta As EBLLCadContaBancaria)

        InserirDadosContaBancaria(conta)

    End Sub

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

    Public Function Imprimir(ordenar_por As String) As Object Implements IBLLConta.Imprimir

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

End Class
