Public Class StudentLoanForm

    '===========================================================
    ' Form Shown Event
    '===========================================================
    Private Sub StudentLoanForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        txtStudentName.Focus()
        btnRepayment.Enabled = False
    End Sub


    '===========================================================
    ' Check Eligibility Button
    '===========================================================
    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click

        If txtStudentName.Text = "" Or txtGPA.Text = "" Or txtIncome.Text = "" Or txtLoanAmount.Text = "" Then
            MessageBox.Show("Please complete all fields.")
            Exit Sub
        End If

        Dim gpa As Double = Val(txtGPA.Text)
        Dim income As Double = Val(txtIncome.Text)

        If gpa >= 2.5 And income < 40000 Then
            MessageBox.Show("Loan Application Approved")
            btnRepayment.Enabled = True
        Else
            MessageBox.Show("Loan Application Rejected")
            btnRepayment.Enabled = False
        End If

    End Sub


    '===========================================================
    ' Repayment Calculation
    '===========================================================
    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click

        Dim P As Double = Val(txtLoanAmount.Text)

        Dim r As Double = 0.08 / 12
        Dim n As Integer = 60

        Dim M As Double
        M = (P * r * Math.Pow(1 + r, n)) / (Math.Pow(1 + r, n) - 1)

        Dim totalRepayment As Double = M * n

        txtMonthlyRepayment.Text = "₵" & M.ToString("N2")
        txtTotalRepayment.Text = "₵" & totalRepayment.ToString("N2")

    End Sub


    '===========================================================
    ' Clear Button
    '===========================================================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtStudentName.Clear()
        txtGPA.Clear()
        txtIncome.Clear()
        txtLoanAmount.Clear()
        txtMonthlyRepayment.Clear()
        txtTotalRepayment.Clear()

        btnRepayment.Enabled = False
        txtStudentName.Focus()

    End Sub


    '===========================================================
    ' Back Button
    '===========================================================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Hide()
    End Sub


    '===========================================================
    ' INPUT VALIDATION
    '===========================================================

    ' GPA allows decimals
    Private Sub txtGPA_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGPA.KeyPress

        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "."c Then
            e.Handled = True
        End If

        If e.KeyChar = "."c And txtGPA.Text.Contains(".") Then
            e.Handled = True
        End If

    End Sub


    ' Income numbers only
    Private Sub txtIncome_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIncome.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    ' Loan Amount numbers only
    Private Sub txtLoanAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLoanAmount.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    ' Prevent numbers in name
    Private Sub txtStudentName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStudentName.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

End Class
