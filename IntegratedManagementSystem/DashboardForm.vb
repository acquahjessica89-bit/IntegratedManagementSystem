Public Class DashboardForm

    '===========================================================
    ' Dashboard Form Load Event
    '===========================================================
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    '===========================================================
    ' Hospital Billing Button
    ' Opens Hospital Billing Module
    '===========================================================
    Private Sub btnHospital_Click(sender As Object, e As EventArgs) Handles btnHospital.Click

        HospitalBillingForm.Show()
        Me.Hide()

    End Sub

    '===========================================================
    ' Student Loan Button
    ' Opens Student Loan Module
    '===========================================================
    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click

        StudentLoanForm.Show()
        Me.Hide()

    End Sub

    '===========================================================
    ' Logout Button
    ' Clears login credentials and returns user to Login Form
    '===========================================================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        LoginForm.ClearCredentials()   'Clear stored username and password
        LoginForm.Show()               'Return to login screen
        Me.Hide()                      'Hide dashboard

    End Sub

    Private Sub lblInstructions_Click(sender As Object, e As EventArgs) Handles lblInstructions.Click

    End Sub
End Class
