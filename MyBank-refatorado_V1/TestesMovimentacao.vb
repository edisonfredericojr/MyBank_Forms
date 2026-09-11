Option Strict On
Imports System
Imports System.Collections.Generic

' Simulação exclusiva deste executável de testes; não integra a solution.
' Compila os arquivos reais da BLL contra a superfície CRUD usada nesta etapa.
Namespace Globais
    Public Enum Tipo_Banco
        Generico
    End Enum
    Public Interface ICrudGenerico
        Function ExibirUnico(Of T)(sql As String, tipo As Tipo_Banco) As T
        Function ExibirRegistros(Of T)(sql As String, tipo As Tipo_Banco) As List(Of T)
        Function Atualizar(ByRef entradas As Dictionary(Of String, Object), ByRef tabela As String, tipo As Tipo_Banco, filtro As CrudGenerico.Filtro) As Boolean
        Function Inserir(ByRef entradas As Dictionary(Of String, Object), ByRef tabela As String, tipo As Tipo_Banco) As Object
    End Interface
    Public Class CrudGenerico
        Implements ICrudGenerico
        Public Shared Conta As EBLLContaBancaria
        Public Shared Movimentos As List(Of EBLLMovimentacao)
        Public Shared Entrada As Dictionary(Of String, Object)
        Public Shared Consultas, Updates, Inserts As Integer
        Public Shared FalhaUpdate, FalhaInsert As Boolean
        Public Shared UltimoSql, UltimoFiltro As String
        Public Class Filtro
            Public Sub AddCondicao(texto As String, valor As Object)
                UltimoFiltro = String.Format(texto, valor)
            End Sub
        End Class
        Public Shared Sub Resetar()
            Conta = New EBLLContaBancaria With {.codigo_conta = 42, .saldo = 100D}
            Movimentos = New List(Of EBLLMovimentacao)
            Entrada = Nothing
            Consultas = 0 : Updates = 0 : Inserts = 0
            FalhaUpdate = False : FalhaInsert = False
        End Sub
        Public Function ExibirUnico(Of T)(sql As String, tipo As Tipo_Banco) As T Implements ICrudGenerico.ExibirUnico
            Consultas += 1 : UltimoSql = sql
            Return CType(CObj(Conta), T)
        End Function
        Public Function ExibirRegistros(Of T)(sql As String, tipo As Tipo_Banco) As List(Of T) Implements ICrudGenerico.ExibirRegistros
            Consultas += 1 : UltimoSql = sql
            Return CType(CObj(Movimentos), List(Of T))
        End Function
        Public Function Atualizar(ByRef entradas As Dictionary(Of String, Object), ByRef tabela As String, tipo As Tipo_Banco, filtro As Filtro) As Boolean Implements ICrudGenerico.Atualizar
            Updates += 1
            If FalhaUpdate Then Return False
            Conta.saldo = CDec(entradas("saldo"))
            Return True
        End Function
        Public Function Inserir(ByRef entradas As Dictionary(Of String, Object), ByRef tabela As String, tipo As Tipo_Banco) As Object Implements ICrudGenerico.Inserir
            Inserts += 1 : Entrada = entradas
            Return Not FalhaInsert
        End Function
    End Class
End Namespace

Module Testes
    Private total As Integer
    Private Sub Verificar(ok As Boolean, nome As String)
        If Not ok Then Throw New Exception("FALHOU: " & nome)
        total += 1
        Console.WriteLine("OK: " & nome)
    End Sub
    Private Sub Rejeitar(acao As Action, nome As String)
        Dim rejeitou As Boolean
        Try
            acao()
        Catch ex As ArgumentException
            rejeitou = True
        Catch ex As InvalidOperationException
            rejeitou = True
        End Try
        Verificar(rejeitou, nome)
    End Sub
    Sub Main()
        Dim bll As IBLLMovimentacao = New BLLMovimentacao
        For Each valor In New Decimal() {0D, -1D, 0.001D, 100000000D}
            Globais.CrudGenerico.Resetar()
            Rejeitar(Sub() bll.Creditar(42, valor, ""), "valor inválido " & valor.ToString())
            Verificar(Globais.CrudGenerico.Consultas = 0, "rejeição antes do CRUD")
        Next
        For Each codigo In New Integer() {0, -1}
            Rejeitar(Sub() bll.Creditar(codigo, 1D, ""), "código inválido")
        Next
        Rejeitar(Sub() bll.Creditar(42, 1D, New String("x"c, 201)), "observação longa")
        Globais.CrudGenerico.Resetar()
        Verificar(bll.Creditar(42, 10.25D, New String("x"c, 200)) = 110.25D, "crédito e retorno do saldo")
        Verificar(Globais.CrudGenerico.UltimoFiltro = "codigo_conta = 42", "atualização da conta escolhida")
        Verificar(CInt(Globais.CrudGenerico.Entrada("codigo_conta")) = 42 AndAlso CByte(Globais.CrudGenerico.Entrada("tipo")) = 1, "destino e tipo do crédito")
        Verificar(Not Globais.CrudGenerico.Entrada.ContainsKey("id_transacao") AndAlso Not Globais.CrudGenerico.Entrada.ContainsKey("data_transacao"), "identidade e timestamp gerados pelo banco")
        Globais.CrudGenerico.Resetar()
        Verificar(bll.Debitar(42, 100D, Nothing) = 0D, "saque do saldo completo")
        Verificar(CByte(Globais.CrudGenerico.Entrada("tipo")) = 2 AndAlso CStr(Globais.CrudGenerico.Entrada("observacao")) = "", "débito e observação nula")
        Globais.CrudGenerico.Resetar()
        Rejeitar(Sub() bll.Debitar(42, 100.01D, ""), "saldo insuficiente")
        Verificar(Globais.CrudGenerico.Updates = 0 AndAlso Globais.CrudGenerico.Inserts = 0, "saldo insuficiente não grava")
        Globais.CrudGenerico.Resetar()
        Globais.CrudGenerico.Conta = Nothing
        Rejeitar(Sub() bll.Creditar(42, 1D, ""), "conta inexistente")
        Globais.CrudGenerico.Resetar()
        Globais.CrudGenerico.FalhaUpdate = True
        Rejeitar(Sub() bll.Creditar(42, 1D, ""), "falha no saldo")
        Verificar(Globais.CrudGenerico.Inserts = 0, "não registra após falha do saldo")
        Globais.CrudGenerico.Resetar()
        Globais.CrudGenerico.FalhaInsert = True
        Rejeitar(Sub() bll.Creditar(42, 1D, ""), "falha no lançamento é propagada")
        Verificar(Globais.CrudGenerico.Conta.saldo = 101D, "limitação documentada: sem rollback nesta fase")
        Globais.CrudGenerico.Resetar()
        Verificar(bll.ObterExtrato(42).Count = 0, "extrato vazio válido")
        Verificar(Globais.CrudGenerico.UltimoSql.Contains("codigo_conta = 42 ORDER BY data_transacao, id_transacao"), "extrato filtrado e ordenado")
        Globais.CrudGenerico.Movimentos = Nothing
        Rejeitar(Sub() bll.ObterExtrato(42), "falha de consulta não vira extrato vazio")
        Rejeitar(Sub() bll.ObterExtrato(-1), "extrato rejeita conta inválida")
        Globais.CrudGenerico.Resetar()
        Globais.CrudGenerico.Conta.saldo = 99999999.99D
        Rejeitar(Sub() bll.Creditar(42, 0.01D, ""), "limite de saldo")
        Console.WriteLine(total.ToString() & " verificações aprovadas.")
    End Sub
End Module
