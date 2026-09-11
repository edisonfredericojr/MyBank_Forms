Imports Globais
Imports EcleticaBox

Public Class BLLValidacoesCadastrais
    Public Function ValidarCpf(cpf As String)
        'Object Null Reference - Objeto não está instanciado, ou seja, o valor dele é NULL
        'NULL É DIFERENTE DE VAZIO!!!!!!!!!!!!!!!!

        cpf = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cpf)))

        If cpf.Length <> 11 Then

            Return False

        End If

        Dim cpf_digito_01 As Integer = cpf.Substring(0, 1)
        Dim cpf_digito_02 As Integer = cpf.Substring(1, 1)
        Dim cpf_digito_03 As Integer = cpf.Substring(2, 1)
        Dim cpf_digito_04 As Integer = cpf.Substring(3, 1)
        Dim cpf_digito_05 As Integer = cpf.Substring(4, 1)
        Dim cpf_digito_06 As Integer = cpf.Substring(5, 1)
        Dim cpf_digito_07 As Integer = cpf.Substring(6, 1)
        Dim cpf_digito_08 As Integer = cpf.Substring(7, 1)
        Dim cpf_digito_09 As Integer = cpf.Substring(8, 1)
        Dim cpf_digito_verificador_01 As Integer = cpf.Substring(9, 1)
        Dim cpf_digito_verificador_02 As Integer = cpf.Substring(10, 1)
        Dim soma_cpf_dig_verificador_01, soma_cpf_dig_verificador_02 As Integer

        'Algoritimo para validar o primeiro digito verificador do CPF :
        'Multiplica-se os 09 primeiros dígitos do CPF pela sequência decrescente de números de 10 à 02:
        '10,9,8,7,6,7,4,3,2

        soma_cpf_dig_verificador_01 = (cpf_digito_01 * 10) + (cpf_digito_02 * 9) + (cpf_digito_03 * 8) + (cpf_digito_04 * 7) +
                                      (cpf_digito_05 * 6) + (cpf_digito_06 * 5) + (cpf_digito_07 * 4) + (cpf_digito_08 * 3) + (cpf_digito_09 * 2)

        Dim sobra_cpf_dig_verificador_01 As Integer = (soma_cpf_dig_verificador_01 * 10) Mod 11

        If sobra_cpf_dig_verificador_01 = 10 Then

            sobra_cpf_dig_verificador_01 = 0

        End If

        If sobra_cpf_dig_verificador_01 <> cpf_digito_verificador_01 Then

            Return False

        End If

        'Algoritimo para validar o segundo digito verificador do CPF :
        'Multiplica-se os 09 primeiros dígitos E o primeiro digito verificador do CPF,
        'pela sequência decrescente de números de 11 à 02:
        '11,10,9,8,7,6,7,4,3,2

        soma_cpf_dig_verificador_02 = (cpf_digito_01 * 11) + (cpf_digito_02 * 10) + (cpf_digito_03 * 9) +
                                      (cpf_digito_04 * 8) + (cpf_digito_05 * 7) + (cpf_digito_06 * 6) +
                                      (cpf_digito_07 * 5) + (cpf_digito_08 * 4) + (cpf_digito_09 * 3) + (cpf_digito_verificador_01 * 2)

        Dim sobra_cpf_dig_verificador_02 As Integer = (soma_cpf_dig_verificador_02 * 10) Mod 11

        If sobra_cpf_dig_verificador_02 = 10 Then

            sobra_cpf_dig_verificador_02 = 0

        End If

        If sobra_cpf_dig_verificador_02 <> cpf_digito_verificador_02 Then

            Return False

        End If

        Return True

    End Function

    Public Function ValidarCnpj(cnpj As String)

        cnpj = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cnpj)))

        If cnpj.Length <> 14 Then

            Return False

        End If

        Dim cnpj_digito_01 As Integer = cnpj.Substring(0, 1)
        Dim cnpj_digito_02 As Integer = cnpj.Substring(1, 1)
        Dim cnpj_digito_03 As Integer = cnpj.Substring(2, 1)
        Dim cnpj_digito_04 As Integer = cnpj.Substring(3, 1)
        Dim cnpj_digito_05 As Integer = cnpj.Substring(4, 1)
        Dim cnpj_digito_06 As Integer = cnpj.Substring(5, 1)
        Dim cnpj_digito_07 As Integer = cnpj.Substring(6, 1)
        Dim cnpj_digito_08 As Integer = cnpj.Substring(7, 1)
        Dim cnpj_digito_09 As Integer = cnpj.Substring(8, 1)
        Dim cnpj_digito_10 As Integer = cnpj.Substring(9, 1)
        Dim cnpj_digito_11 As Integer = cnpj.Substring(10, 1)
        Dim cnpj_digito_12 As Integer = cnpj.Substring(11, 1)
        Dim cnpj_dig_vericador_01 As Integer = cnpj.Substring(12, 1)
        Dim cnpj_dig_vericador_02 As Integer = cnpj.Substring(13, 1)
        Dim soma_cnpj_dig_verificador_01, soma_cnpj_dig_verificador_02 As Integer

        'Algoritimo para validar o primeiro digito verificar de CNPJ:
        'Distribua os 12 primeiros dígitos do CNPJ, multiplicando-os na sequencia:
        '5,4,3,2,9,8,7,6,5,4,3,2

        soma_cnpj_dig_verificador_01 = (cnpj_digito_01 * 5) + (cnpj_digito_02 * 4) + (cnpj_digito_03 * 3) + (cnpj_digito_04 * 2) +
                              (cnpj_digito_05 * 9) + (cnpj_digito_06 * 8) + (cnpj_digito_07 * 7) + (cnpj_digito_08 * 6) +
                              (cnpj_digito_09 * 5) + (cnpj_digito_10 * 4) + (cnpj_digito_11 * 3) + (cnpj_digito_12 * 2)

        Dim sobra_cnpj_dig_verificador_01 As Integer = soma_cnpj_dig_verificador_01 Mod 11

        If sobra_cnpj_dig_verificador_01 < 2 Then

            sobra_cnpj_dig_verificador_01 = 0

        Else

            sobra_cnpj_dig_verificador_01 = (11 - (sobra_cnpj_dig_verificador_01))

        End If

        If sobra_cnpj_dig_verificador_01 <> cnpj_dig_vericador_01 Then

            Return False

        End If

        'Algoritimo para validar o segundo digito verificar de CNPJ:
        'Distribua os 12 primeiros dígitos E o primeiro digito verificador do CNPJ , multiplicando-os na sequencia:
        '6,5,4,3,2,9,8,7,6,5,4,3,2

        soma_cnpj_dig_verificador_02 = (cnpj_digito_01 * 6) + (cnpj_digito_02 * 5) + (cnpj_digito_03 * 4) + (cnpj_digito_04 * 3) +
                                (cnpj_digito_05 * 2) + (cnpj_digito_06 * 9) + (cnpj_digito_07 * 8) + (cnpj_digito_08 * 7) +
                                (cnpj_digito_09 * 6) + (cnpj_digito_10 * 5) + (cnpj_digito_11 * 4) + (cnpj_digito_12 * 3) +
                                (cnpj_dig_vericador_01 * 2)

        Dim sobra_cnpj_dig_verificador_02 As Integer = soma_cnpj_dig_verificador_02 Mod 11

        If sobra_cnpj_dig_verificador_02 < 2 Then

            sobra_cnpj_dig_verificador_02 = 0

        Else

            sobra_cnpj_dig_verificador_02 = (11 - (sobra_cnpj_dig_verificador_02))

        End If

        If sobra_cnpj_dig_verificador_02 <> cnpj_dig_vericador_02 Then

            Return False

        End If

        Return True

    End Function

    Public Function ValidarNome(nome As String)

        nome = RetornaLetras(LimparCaracteresPerigosos(LimparTexto(nome)))

        If nome.Length < 3 OrElse nome.All(Function(c) c = " "c) Then

            Return False

        End If

        Return True

    End Function

    Public Function ValidarNumeroTelefone(numero_celular As String)

        numero_celular = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(numero_celular)))

        If numero_celular.Length <> 11 Then

            Return False

        End If

        Return True

    End Function

    Public Function ValidarCep(cep As String)

        cep = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cep)))

        If cep.Length <> 8 Then

            Return False

        End If

        Return True

    End Function

    Public Function ValidarNumeroResidencial(numero_residencia As String)

        numero_residencia = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(numero_residencia)))

        If numero_residencia < 1 Then

            Return False

        End If

        Return True

    End Function

End Class
