Imports System.Text
Imports EcleticaBox
Imports Globais
Imports BLL.Implementacao
Public Class BLLCadCliente

    Implements IBLLCadCliente

    Dim _crud As ICrudGenerico = New CrudGenerico

    Private Function CarregarCliente(codigoCliente As ULong) As EBLLCliente Implements IBLLCadCliente.CarregarCliente

        Try

            Dim sql As New StringBuilder()

            sql.AppendFormat("SELECT * ")
            sql.AppendFormat("FROM clientes ")
            sql.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente)

            Dim cliente As EBLLCliente = _crud.ExibirUnico(Of EBLLCliente)(sql.ToString(), Tipo_Banco.Generico)

            Return cliente

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    'Public Function ExibirCliente(codigoCliente As ULong) As EBLLCliente

    '    Return CarregarCliente(codigoCliente)

    'End Function

    Private Sub ExcluirCliente(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente) Implements IBLLCadCliente.ExcluirCliente

        Dim entradas As New Dictionary(Of String, Object)
        Dim condicoes As New CrudGenerico.Filtro

        entradas.Add("codigo_cliente", conta.codigo_cliente)
        condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente)

        _crud.Deletar("clientes", Tipo_Banco.Generico, condicoes)
        entradas.Clear()
        condicoes.Clear()

    End Sub

    'Public Sub ExcluirDadosCliente(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente)

    '    ExcluirCliente(conta, cliente)

    'End Sub

    Private Function InserirDadosCliente(cliente As EBLLCliente) Implements IBLLCadCliente.InserirDadosCliente

        Try

            Dim entradas As New Dictionary(Of String, Object) From {
                {"codigo_cliente", cliente.codigo_cliente},
                {"cpf_cnpj", cliente.cpf_cnpj},
                {"nome", cliente.nome},
                {"email", cliente.email},
                {"telefone", cliente.telefone},
                {"celular", cliente.celular},
                {"foto", cliente.foto},
                {"tipo_cliente", cliente.tipo_cliente},
                {"categoria", cliente.categoria}
            }

            If Not CBool(_crud.Inserir(entradas, "clientes", Tipo_Banco.Generico)) Then Return False

            Return True

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

    End Function

    'Public Function GravarDadosCliente(cliente As EBLLCliente)

    '    Return InserirDadosCliente(cliente)

    'End Function

    ' Atualiza apenas os campos cadastrais; saldo não pertence a este método.
    Private Sub AtualizarCadastro(dados As EBLLCliente) Implements IBLLCadCliente.AtualizarCadastro
        If dados Is Nothing OrElse dados.codigo_cliente <= 0 Then Throw New ArgumentException("Cadastro não selecionado.")
        Dim entradas As New Dictionary(Of String, Object) From {
            {"nome", dados.nome},
            {"email", dados.email},
            {"telefone", dados.telefone},
            {"celular", dados.celular},
            {"foto", dados.foto},
            {"tipo_cliente", dados.tipo_cliente},
            {"categoria", dados.categoria}
        }
        Dim condicoes As New CrudGenerico.Filtro
        condicoes.AddCondicao("codigo_cliente = {0}", dados.codigo_cliente)
        If Not _crud.Atualizar(entradas, "clientes", Tipo_Banco.Generico, condicoes) Then
            Throw New InvalidOperationException("Não foi possível atualizar o cadastro: clientes.")
        End If
    End Sub

    Private Function CarregarPorCpf(cpf As String) As EBLLCliente Implements IBLLCadCliente.CarregarPorCpf
        ' A validação do formulário aceita CPF/CNPJ numérico e seus separadores.
        If String.IsNullOrWhiteSpace(cpf) OrElse cpf.Any(Function(c) Not Char.IsDigit(c) AndAlso ".-/ ".IndexOf(c) < 0) Then
            Throw New ArgumentException("CPF/CNPJ inválido.")
        End If
        Return _crud.ExibirUnico(Of EBLLCliente)("SELECT nome, cpf_cnpj FROM clientes WHERE cpf_cnpj = '" & cpf & "'", Tipo_Banco.Generico)
    End Function
End Class