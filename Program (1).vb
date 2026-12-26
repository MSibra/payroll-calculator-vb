Imports PayrollDemo.Core
Imports System.Globalization

Public Module Program
    Private failures As Integer
    Private passed As Integer

    Public Function Main() As Integer
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES")
        Check("Fórmula original", Sub()
                                      Dim r = Calculator.Calculate(2000D)
                                      Equal(260D, r.Deduction)
                                      Equal(2240D, r.NetPay)
                                  End Sub)
        Check("El complemento no se incluye en la deducción", Sub()
                                                                 Equal(100D, Calculator.Calculate(1000D, 500D, 10D).Deduction)
                                                             End Sub)
        Check("Sin deducción", Sub() Equal(1250D, Calculator.Calculate(1000D, 250D, 0D).NetPay))
        Check("Sin complemento", Sub() Equal(870D, Calculator.Calculate(1000D, 0D, 13D).NetPay))
        Check("Deducción del 100 %", Sub() Equal(500D, Calculator.Calculate(1000D, 500D, 100D).NetPay))
        Check("Base cero", Sub() Equal(500D, Calculator.Calculate(0D).NetPay))
        Check("Redondeo de medio céntimo", Sub()
                                              Dim r = Calculator.Calculate(0.05D, 0D, 10D)
                                              Equal(0.01D, r.Deduction)
                                              Equal(0.04D, r.NetPay)
                                          End Sub)
        Check("Importes y porcentaje decimales", Sub() Equal(1123.67D, Calculator.Calculate(1000.25D, 247.75D, 12.43D).NetPay))
        Check("Límite superior", Sub() Equal(2000000D, Calculator.Calculate(1000000D, 1000000D, 0D).NetPay))
        Check("Coma decimal", Sub() Equal(123.45D, Calculator.ParseInput("123,45", "Base")))
        Check("Punto decimal", Sub() Equal(123.45D, Calculator.ParseInput("123.45", "Base")))
        Check("Ignorar espacio exterior", Sub() Equal(13D, Calculator.ParseInput(" 13 ", "Deducción")))
        Check("Formato vacío", Sub() Reject(Of FormatException)(Sub() Calculator.ParseInput(" ", "Base")))
        Check("Formato no numérico", Sub() Reject(Of FormatException)(Sub() Calculator.ParseInput("abc", "Base")))
        Check("Sin separador de miles", Sub() Reject(Of FormatException)(Sub() Calculator.ParseInput("1.234,56", "Base")))
        Check("Sin notación científica", Sub() Reject(Of FormatException)(Sub() Calculator.ParseInput("2e3", "Base")))
        Check("Base negativa", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(-1D)))
        Check("Base excesiva", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000000.01D)))
        Check("Complemento negativo", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000D, -1D)))
        Check("Complemento excesivo", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000D, 1000000.01D)))
        Check("Porcentaje negativo", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000D, 0D, -0.01D)))
        Check("Porcentaje mayor que 100", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000D, 0D, 100.01D)))
        Check("Precisión del importe", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000.001D)))
        Check("Precisión del porcentaje", Sub() Reject(Of ArgumentOutOfRangeException)(Sub() Calculator.Calculate(1000D, 0D, 13.001D)))

        Console.WriteLine($"{passed} correctas, {failures} fallidas.")
        Return If(failures = 0, 0, 1)
    End Function

    Private Sub Check(name As String, test As Action)
        Try
            test()
            passed += 1
            Console.WriteLine("OK  " & name)
        Catch ex As Exception
            failures += 1
            Console.Error.WriteLine("ERROR  " & name & " — " & ex.Message)
        End Try
    End Sub

    Private Sub Equal(expected As Decimal, actual As Decimal)
        If expected <> actual Then
            Throw New Exception($"Esperado {expected}; obtenido {actual}.")
        End If
    End Sub

    Private Sub Reject(Of T As Exception)(test As Action)
        Try
            test()
        Catch ex As Exception When TypeOf ex Is T
            Return
        End Try
        Throw New Exception("La entrada inválida no fue rechazada con la excepción esperada.")
    End Sub
End Module
