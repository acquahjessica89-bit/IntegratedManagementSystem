Public Class LoginForm

    '===========================================================
    ' Form Shown Event
    ' This event runs after the form is fully displayed.
    ' The cursor is forced to stay in the Username textbox.
    '===========================================================
    Private Sub LoginForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        txtUsername.Focus()
    End Sub

    '===========================================================
    ' Login Button Click Event
    ' Checks user login credentials.
    '===========================================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If txtUsername.Text = "admin" And txtPassword.Text = "level300" Then

            DashboardForm.Show()
            Me.Hide()

        Else
            MessageBox.Show("Invalid Login Credentials")
        End If

    End Sub

    '===========================================================
    ' Exit Button Click Event
    ' Closes the application.
    '===========================================================
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    '===========================================================
    ' Username Validation
    ' Prevents numbers from being entered in username field.
    '===========================================================
    Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress

        If Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If

    End Sub

    '===========================================================
    ' Method to Clear Login Credentials
    ' This improves security after user logout.
    '===========================================================
    Public Sub ClearCredentials()

        txtUsername.Clear()
        txtPassword.Clear()

        txtUsername.Focus()

    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class
