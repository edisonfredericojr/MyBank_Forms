Public Class BLLEstruturaDataTable
    Implements IBLLEstruturaDataTable

    Private Function GerarDataTableCadastroContasBancarias() As DataTable Implements IBLLEstruturaDataTable.GerarDataTableCadastroContasBancarias

        Try

            Dim dt As New DataTable("contas_bancarias")

            ' Contas bancárias
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_conta", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_cliente", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "numero", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "tipo", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "agencia", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "saldo", .DataType = GetType(Decimal), .DefaultValue = 0.00D})

            ' Clientes
            dt.Columns.Add(New DataColumn With {.ColumnName = "cpf_cnpj", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "nome", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "email", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "telefone", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "celular", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "foto", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "tipo_cliente", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "categoria", .DataType = GetType(String), .DefaultValue = String.Empty})

            ' Endereços
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_endereco", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "cep", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "endereco", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "numero_endereco", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "complemento", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "referencia", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "bairro", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "cidade", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "estado", .DataType = GetType(String), .DefaultValue = String.Empty})

            Return dt

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Function GerarDataTableContasBancarias() As DataTable Implements IBLLEstruturaDataTable.GerarDataTableContasBancarias

        Try

            Dim dt As New DataTable("contas_bancarias")

            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_conta", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_cliente", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "numero", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "tipo", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "agencia", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "saldo", .DataType = GetType(Decimal), .DefaultValue = 0.00D})

            Return dt

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Function GerarDataTableClientes() As DataTable Implements IBLLEstruturaDataTable.GerarDataTableClientes

        Try
            Dim dt As New DataTable("clientes")

            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_cliente", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "cpf_cnpj", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "nome", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "email", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "telefone", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "celular", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "foto", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "tipo_cliente", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "categoria", .DataType = GetType(String), .DefaultValue = String.Empty})

            Return dt

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Function GerarDataTableEnderecos() As DataTable Implements IBLLEstruturaDataTable.GerarDataTableEnderecos

        Try
            Dim dt As New DataTable("enderecos_clientes")

            dt.TableName = "contas_bancarias"
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_endereco", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "codigo_cliente", .DataType = GetType(ULong), .DefaultValue = Nothing})
            dt.Columns.Add(New DataColumn With {.ColumnName = "cep", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "endereco", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "numero", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "complemento", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "referencia", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "bairro", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "cidade", .DataType = GetType(String), .DefaultValue = String.Empty})
            dt.Columns.Add(New DataColumn With {.ColumnName = "estado", .DataType = GetType(String), .DefaultValue = String.Empty})

            Return dt

        Catch ex As Exception
            Throw
        End Try

    End Function

    Friend Function ObterDataTableContas() As DataTable
        Return GerarDataTableContasBancarias()
    End Function

    Friend Function ObterDataTableClientes()
        Return GerarDataTableClientes()
    End Function
    Friend Function ObterDataTableEnderecos()
        Return GerarDataTableEnderecos()
    End Function
    Friend Function ObterDataTableDadosContasBancarias()
        Return GerarDataTableCadastroContasBancarias()
    End Function

End Class
