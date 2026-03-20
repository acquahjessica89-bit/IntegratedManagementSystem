Public Class HospitalBillingForm

    '===========================================================
    ' Form Shown Event
    ' Runs after the form is fully displayed.
    ' Initializes Ward Type list and sets cursor focus.
    '===========================================================
    Private Sub HospitalBillingForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        txtPatientName.Focus()

        ' Populate Ward Type ComboBox list
        cboWardType.Items.Clear()
        cboWardType.Items.Add("General Ward")
        cboWardType.Items.Add("Semi-Private")
        cboWardType.Items.Add("Private")

        cboWardType.SelectedIndex = -1

    End Sub


    '===========================================================
    ' Calculate Bill Button Click Event
    '===========================================================
    Private Sub btnCalculateBill_Click(sender As Object, e As EventArgs) Handles btnCalculateBill.Click

        If txtPatientName.Text = "" Or cboWardType.Text = "" Or txtDays.Text = "" Then
            MessageBox.Show("Please fill all required fields.")
            Exit Sub
        End If

        Dim wardRate As Integer

        Select Case cboWardType.Text
            Case "General Ward"
                wardRate = 200
            Case "Semi-Private"
                wardRate = 350
            Case "Private"
                wardRate = 500
        End Select

        Dim days As Integer = Val(txtDays.Text)

        Dim wardCharges As Double = wardRate * days

        Dim treatment As Double = 0
        If chkLab.Checked Then treatment += 150
        If chkXray.Checked Then treatment += 100
        If chkSurgery.Checked Then treatment += 1000

        Dim subtotal As Double = wardCharges + treatment
        Dim vat As Double = subtotal * 0.12
        Dim finalBill As Double = subtotal + vat


        ' Ghana Cedis formatting
        txtSubtotal.Text = "₵" & subtotal.ToString("N2")
        txtVAT.Text = "₵" & vat.ToString("N2")
        txtFinalBill.Text = "₵" & finalBill.ToString("N2")


        If finalBill > 5000 Then
            txtCategory.Text = "Premium Billing Category"
        Else
            txtCategory.Text = "Standard Billing"
        End If

    End Sub


    '===========================================================
    ' Back Button Event
    '===========================================================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Hide()
    End Sub


    '===========================================================
    ' Clear Button Event
    '===========================================================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtPatientName.Clear()
        txtDays.Clear()
        txtSubtotal.Clear()
        txtVAT.Clear()
        txtFinalBill.Clear()
        txtCategory.Clear()

        chkLab.Checked = False
        chkXray.Checked = False
        chkSurgery.Checked = False

        cboWardType.SelectedIndex = -1

        txtPatientName.Focus()

    End Sub


    '===========================================================
    ' Patient Name Validation
    '===========================================================
    Private Sub txtPatientName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPatientName.KeyPress
        If Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub


    '===========================================================
    ' Days Validation
    '===========================================================
    Private Sub txtDays_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDays.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    Private Sub HospitalBillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class
