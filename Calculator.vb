Imports System.Globalization

''' <summary>Resultado del ejercicio, expresado en unidades monetarias.</summary>
Public NotInheritable Class CalculationResult
    Public ReadOnly Property BasePay As Decimal
    Public ReadOnly Property Bonus As Decimal
    Public ReadOnly Property Deduction As Decimal
    Public ReadOnly Property NetPay As Decimal

    Friend Sub New(basePay As Decimal, bonus As Decimal, deduction As Decimal)
        Me.BasePay = basePay
        Me.Bonus = bonus
        Me.Deduction = deduction
        Me.NetPay = basePay + bonus - deduction
    End Sub
End Class

Public NotInheritable Class Calculator
    Public Const DefaultRate As Decimal = 13D
    Public Const DefaultBonus As Decimal = 500D
    Public Const MaxAmount As Decimal = 1000000D

    Private Sub New()
    End Sub

    Public Shared Function Calculate(basePay As Decimal,
                                     Optional bonus As Decimal = DefaultBonus,
                                     Optional ratePercent As Decimal = DefaultRate) As CalculationResult
        Validate(basePay, MaxAmount, "Sueldo base")
        Validate(bonus, MaxAmount, "Complemento")
        Validate(ratePercent, 100D, "Deducción (%)")
        ' El porcentaje se aplica solo al sueldo base, como en el ejercicio inicial.
        Dim deduction As Decimal = Decimal.Round(basePay * ratePercent / 100D, 2, MidpointRounding.AwayFromZero)
        Return New CalculationResult(basePay, bonus, deduction)
    End Function

    Private Shared Sub Validate(value As Decimal, max As Decimal, field As String)
        If value < 0D OrElse value > max OrElse Decimal.Round(value, 2) <> value Then
            Throw New ArgumentOutOfRangeException(field, "Usa un valor entre 0 y " & max.ToString(CultureInfo.InvariantCulture) & " con hasta dos decimales.")
        End If
    End Sub

    Public Shared Function ParseInput(text As String, field As String) As Decimal
        If String.IsNullOrWhiteSpace(text) Then
            Throw New FormatException(field & ": introduce un valor.")
        End If
        Dim value As Decimal
        ' Aceptar coma o punto decimal, pero nunca separadores de miles ni ambos signos.
        Dim normalized As String = text.Trim().Replace(","c, "."c)
        If Not Decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint Or NumberStyles.AllowLeadingSign,
                                CultureInfo.InvariantCulture, value) Then
            Throw New FormatException(field & ": introduce un número sin separador de miles.")
        End If
        Return value
    End Function
End Class
