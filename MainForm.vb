Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports PayrollDemo.Core

Public NotInheritable Class MainForm
    Inherits Form

    Private ReadOnly baseBox As New TextBox()
    Private ReadOnly bonusBox As New TextBox()
    Private ReadOnly rateBox As New TextBox()
    Private ReadOnly deductionLabel As New Label()
    Private ReadOnly netLabel As New Label()
    Private ReadOnly statusLabel As New Label()
    Private ReadOnly culture As CultureInfo = CultureInfo.GetCultureInfo("es-ES")
    Private ReadOnly ink As Color = Color.FromArgb(24, 49, 65)
    Private ReadOnly muted As Color = Color.FromArgb(80, 104, 119)
    Private ReadOnly accent As Color = Color.FromArgb(0, 110, 102)

    Public Sub New()
        Text = "Calculadora de sueldo · Ejercicio"
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(680, 520)
        MinimumSize = New Size(610, 540)
        BackColor = Color.FromArgb(243, 246, 248)
        ForeColor = ink
        Font = New Font("Segoe UI", 11.0F)
        AutoScaleMode = AutoScaleMode.Font

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .Padding = New Padding(24),
            .ColumnCount = 1, .RowCount = 5, .BackColor = BackColor
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        Dim title As New Label With {
            .Text = "Calculadora de sueldo", .Dock = DockStyle.Fill, .AutoSize = True,
            .Font = New Font(Font.FontFamily, 21.0F, FontStyle.Bold), .Margin = New Padding(0, 0, 0, 4)
        }
        layout.Controls.Add(title, 0, 0)
        Dim note As New Label With {
            .Text = "Ejercicio de programación con parámetros ficticios. El resultado no es una nómina real.",
            .Dock = DockStyle.Fill, .AutoSize = True, .ForeColor = muted, .Margin = New Padding(0, 0, 0, 14)
        }
        layout.Controls.Add(note, 0, 1)

        Dim fields As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(18),
            .ColumnCount = 2, .RowCount = 6, .AutoScroll = True
        }
        fields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 61.0F))
        fields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 39.0F))
        For i As Integer = 0 To 4
            fields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next
        fields.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        AddField(fields, 0, "Sueldo base (u. m.)", baseBox, "2000")
        AddField(fields, 1, "Complemento (u. m.)", bonusBox, Calculator.DefaultBonus.ToString(culture))
        AddField(fields, 2, "Deducción sobre la base (%)", rateBox, Calculator.DefaultRate.ToString(culture))

        Dim calculateButton As New Button With {
            .Text = "Calcular", .AutoSize = True, .Dock = DockStyle.Fill,
            .BackColor = accent, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat,
            .Padding = New Padding(6), .Margin = New Padding(0, 7, 6, 8), .UseVisualStyleBackColor = False
        }
        calculateButton.FlatAppearance.BorderSize = 0
        Dim resetButton As New Button With {
            .Text = "Restablecer ejemplo", .AutoSize = True, .Dock = DockStyle.Fill,
            .Margin = New Padding(6, 7, 0, 8)
        }
        fields.Controls.Add(calculateButton, 0, 3)
        fields.Controls.Add(resetButton, 1, 3)
        Dim formula As New Label With {
            .Text = "Neto = base + complemento − deducción", .AutoSize = True,
            .ForeColor = muted, .Margin = New Padding(0, 2, 0, 0)
        }
        fields.Controls.Add(formula, 0, 4)
        fields.SetColumnSpan(formula, 2)
        layout.Controls.Add(fields, 0, 2)

        Dim result As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .BackColor = Color.FromArgb(226, 242, 240),
            .ColumnCount = 2, .RowCount = 2, .AutoSize = True, .Padding = New Padding(16),
            .Margin = New Padding(0, 12, 0, 0)
        }
        result.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        result.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        result.Controls.Add(New Label With {.Text = "Deducción (u. m.)", .AutoSize = True, .ForeColor = muted}, 0, 0)
        result.Controls.Add(New Label With {.Text = "Neto estimado (u. m.)", .AutoSize = True, .ForeColor = muted}, 1, 0)
        deductionLabel.AutoSize = True
        deductionLabel.Font = New Font(Font.FontFamily, 18.0F, FontStyle.Bold)
        netLabel.AutoSize = True
        netLabel.Font = New Font(Font.FontFamily, 22.0F, FontStyle.Bold)
        netLabel.ForeColor = accent
        result.Controls.Add(deductionLabel, 0, 1)
        result.Controls.Add(netLabel, 1, 1)
        layout.Controls.Add(result, 0, 3)
        statusLabel.AutoSize = True
        statusLabel.Dock = DockStyle.Fill
        statusLabel.Margin = New Padding(0, 12, 0, 0)
        layout.Controls.Add(statusLabel, 0, 4)
        Controls.Add(layout)

        AddHandler calculateButton.Click, AddressOf CalculateClick
        AddHandler resetButton.Click, AddressOf ResetClick
        AddHandler baseBox.TextChanged, AddressOf InputChanged
        AddHandler bonusBox.TextChanged, AddressOf InputChanged
        AddHandler rateBox.TextChanged, AddressOf InputChanged
        AcceptButton = calculateButton
        UpdateResult()
    End Sub

    Private Sub AddField(panel As TableLayoutPanel, row As Integer, caption As String, field As TextBox, value As String)
        Dim label As New Label With {
            .Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0, 8, 8, 8)
        }
        field.Text = value
        field.AccessibleName = caption
        field.TextAlign = HorizontalAlignment.Right
        field.Dock = DockStyle.Fill
        field.Margin = New Padding(0, 6, 0, 6)
        field.MaxLength = 24
        panel.Controls.Add(label, 0, row)
        panel.Controls.Add(field, 1, row)
    End Sub

    Private Sub CalculateClick(sender As Object, e As EventArgs)
        UpdateResult()
    End Sub

    Private Sub ResetClick(sender As Object, e As EventArgs)
        baseBox.Text = "2000"
        bonusBox.Text = Calculator.DefaultBonus.ToString(culture)
        rateBox.Text = Calculator.DefaultRate.ToString(culture)
        UpdateResult()
    End Sub

    Private Sub InputChanged(sender As Object, e As EventArgs)
        ClearResult()
        statusLabel.ForeColor = muted
        statusLabel.Text = "Datos modificados. Pulsa Calcular."
    End Sub

    Private Sub ClearResult()
        deductionLabel.Text = "—"
        netLabel.Text = "—"
    End Sub

    Private Sub UpdateResult()
        Try
            Dim result As CalculationResult = Calculator.Calculate(
                Calculator.ParseInput(baseBox.Text, "Sueldo base"),
                Calculator.ParseInput(bonusBox.Text, "Complemento"),
                Calculator.ParseInput(rateBox.Text, "Deducción (%)"))
            deductionLabel.Text = result.Deduction.ToString("N2", culture)
            netLabel.Text = result.NetPay.ToString("N2", culture)
            statusLabel.Text = "Cálculo completado con los parámetros indicados."
            statusLabel.ForeColor = accent
        Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is ArgumentOutOfRangeException
            ClearResult()
            statusLabel.Text = ex.Message
            statusLabel.ForeColor = Color.Firebrick
        End Try
    End Sub
End Class
