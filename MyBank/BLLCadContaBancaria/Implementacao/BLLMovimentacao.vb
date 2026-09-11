Option Strict On
Imports Globais
Imports System.Globalization

Public Class BLLMovimentacao
    Implements IBLLMovimentacao

    Private ReadOnly _crud As ICrudGenerico = New CrudGenerico

    Private Function Creditar(codigoConta As Integer, valor As Decimal, observacao As String) As Decimal Implements IBLLMovimentacao.Creditar
        Return Registrar(codigoConta, valor, observacao, EBLLMovimentacao.TipoMovimentacao.Credito)
    End Function

    Private Function Debitar(codigoConta As Integer, valor As Decimal, observacao As String) As Decimal Implements IBLLMovimentacao.Debitar
        Return Registrar(codigoConta, valor, observacao, EBLLMovimentacao.TipoMovimentacao.Debito)
    End Function

    Private Function ObterExtrato(codigoConta As Integer) As List(Of EBLLMovimentacao) Implements IBLLMovimentacao.ObterExtrato
        ValidarConta(codigoConta)
        Dim sql = "SELECT id_transacao, codigo_conta, valor, data_transacao, observacao, tipo FROM transacoes WHERE codigo_conta = " & codigoConta.ToString(CultureInfo.InvariantCulture) & " ORDER BY data_transacao, id_transacao"
        Dim movimentos = _crud.ExibirRegistros(Of EBLLMovimentacao)(sql, Tipo_Banco.Generico)
        If movimentos Is Nothing Then Throw FalhaEsperada(New InvalidOperationException("Não foi possível consultar o extrato."))
        Return movimentos
    End Function

    Private Function Registrar(codigoConta As Integer, valor As Decimal, observacao As String, tipo As EBLLMovimentacao.TipoMovimentacao) As Decimal
        ValidarConta(codigoConta)
        If valor <= 0D OrElse valor > 99999999.99D OrElse Decimal.Round(valor, 2) <> valor Then
            Throw FalhaEsperada(New ArgumentException("Informe um valor positivo, até 99.999.999,99, com no máximo duas casas decimais."))
        End If
        observacao = If(observacao, String.Empty)
        If observacao.Length > 200 Then Throw FalhaEsperada(New ArgumentException("A observação deve ter no máximo 200 caracteres."))

        ' O saldo usado na regra vem do banco, nunca do rótulo do formulário.
        Dim conta = _crud.ExibirUnico(Of EBLLContaBancaria)("SELECT * FROM contas_bancarias WHERE codigo_conta = " & codigoConta.ToString(CultureInfo.InvariantCulture), Tipo_Banco.Generico)
        If conta Is Nothing Then Throw FalhaEsperada(New InvalidOperationException("Conta não encontrada ou consulta indisponível."))
        If tipo = EBLLMovimentacao.TipoMovimentacao.Debito AndAlso valor > conta.saldo Then
            Throw FalhaEsperada(New InvalidOperationException("Saldo em conta insuficiente!"))
        End If
        Dim novoSaldo = conta.saldo + If(tipo = EBLLMovimentacao.TipoMovimentacao.Credito, valor, -valor)
        If novoSaldo > 99999999.99D Then Throw FalhaEsperada(New InvalidOperationException("O saldo excede o limite permitido."))

        ' Padrão CRUD atual do projeto: atualização e inclusão separadas.
        ' Esta etapa não garante atomicidade ou concorrência entre estas gravações.
        Dim entradas As New Dictionary(Of String, Object) From {{"saldo", novoSaldo}}
        Dim condicoes As New CrudGenerico.Filtro
        condicoes.AddCondicao("codigo_conta = {0}", codigoConta)
        If Not _crud.Atualizar(entradas, "contas_bancarias", Tipo_Banco.Generico, condicoes) Then
            Throw FalhaEsperada(New InvalidOperationException("Não foi possível atualizar o saldo. Confira a conta antes de repetir a operação."))
        End If
        entradas = New Dictionary(Of String, Object) From {
            {"codigo_conta", codigoConta}, {"valor", valor},
            {"observacao", observacao}, {"tipo", CByte(tipo)}}
        ' AUTO_INCREMENT e CURRENT_TIMESTAMP são preenchidos pelo MySQL.
        Try
            If Not CBool(_crud.Inserir(entradas, "transacoes", Tipo_Banco.Generico)) Then
                Throw FalhaEsperada(New InvalidOperationException("A inclusão do lançamento não foi confirmada."))
            End If
        Catch ex As InvalidOperationException When ex.Data.Contains("Movimentacao.FalhaEsperada")
            Throw FalhaEsperada(New InvalidOperationException("O saldo foi atualizado, mas o lançamento não foi confirmado. Confira saldo e extrato antes de repetir a operação."))
        Catch ex As Exception
            Throw New InvalidOperationException("O saldo foi atualizado, mas o lançamento não foi confirmado. Confira saldo e extrato antes de repetir a operação.", ex)
        End Try
        Return novoSaldo
    End Function

    ' Marca apenas falhas deliberadas de negocio; erros do CRUD nao recebem a marca.
    Private Shared Function FalhaEsperada(ex As Exception) As Exception
        ex.Data("Movimentacao.FalhaEsperada") = True
        Return ex
    End Function

    Private Shared Sub ValidarConta(codigoConta As Integer)
        If codigoConta <= 0 Then Throw FalhaEsperada(New ArgumentException("Selecione uma conta cadastrada."))
    End Sub
End Class
