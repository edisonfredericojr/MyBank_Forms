Imports System.Text
Imports EcleticaBox
Imports Globais
Imports BLL.Implementacao

Public Class BLLCadEndereco

    Implements IBLLCadEndereco

    ReadOnly _crud As ICrudGenerico = New CrudGenerico

    Private Function CarregarEnderecoCliente(codigoCliente As ULong) As EBLLEnderecoCliente Implements IBLLCadEndereco.CarregarEnderecoCliente

        Try

            Dim sql As New StringBuilder()
            sql.AppendFormat("SELECT * ")
            sql.AppendFormat("FROM enderecos_clientes ")
            sql.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente)

            Dim endereco As EBLLEnderecoCliente = _crud.ExibirUnico(Of EBLLEnderecoCliente)(sql.ToString(), Tipo_Banco.Generico)

            Return endereco

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    'Public Function ExibirEndereco(codigoCliente As ULong) As EBLLEnderecoCliente

    '    Return CarregarEnderecoCliente(codigoCliente)

    'End Function

    Private Sub ExcluirEndereco(ByRef conta As EBLLContaBancaria, ByRef endereco As EBLLEnderecoCliente) Implements IBLLCadEndereco.ExcluirEndereco

        Dim entradas As New Dictionary(Of String, Object)
        Dim condicoes As New CrudGenerico.Filtro

        entradas.Add("codigo_cliente", conta.codigo_cliente)
        condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente)

        _crud.Deletar("enderecos_clientes", Tipo_Banco.Generico, condicoes)
        entradas.Clear()
        condicoes.Clear()

    End Sub

    'Public Sub ExcluirDadosEndereco(ByRef conta As EBLLContaBancaria, ByRef endereco As EBLLEnderecoCliente)

    '    ExcluirEndereco(conta, endereco)

    'End Sub

    Private Function InserirDadosEndereco(endereco As EBLLEnderecoCliente) Implements IBLLCadEndereco.InserirDadosEndereco

        Try

            Dim entradas As New Dictionary(Of String, Object) From {
                {"codigo_endereco", endereco.codigo_endereco},
                {"codigo_cliente", endereco.codigo_cliente},
                {"cep", endereco.cep},
                {"endereco", endereco.endereco},
                {"numero", endereco.numero},
                {"complemento", endereco.complemento},
                {"referencia", endereco.referencia},
                {"bairro", endereco.bairro},
                {"cidade", endereco.cidade},
                {"estado", endereco.estado}
            }

            _crud.Inserir(entradas, "enderecos_clientes", Tipo_Banco.Generico)

            Return True

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

    End Function

    'Public Sub GravarDadosEndereco(endereco As EBLLEnderecoCliente)

    '    InserirDadosEndereco(endereco)

    'End Sub

End Class
