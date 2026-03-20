<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HospitalBillingForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtPatientName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboWardType = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtDays = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.chkLab = New System.Windows.Forms.CheckBox()
        Me.chkXray = New System.Windows.Forms.CheckBox()
        Me.chkSurgery = New System.Windows.Forms.CheckBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblVAT = New System.Windows.Forms.Label()
        Me.lblFinalBill = New System.Windows.Forms.Label()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.btnCalculateBill = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtSubtotal = New System.Windows.Forms.TextBox()
        Me.txtVAT = New System.Windows.Forms.TextBox()
        Me.txtFinalBill = New System.Windows.Forms.TextBox()
        Me.txtCategory = New System.Windows.Forms.TextBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtPatientName
        '
        Me.txtPatientName.Location = New System.Drawing.Point(168, 78)
        Me.txtPatientName.Name = "txtPatientName"
        Me.txtPatientName.Size = New System.Drawing.Size(147, 26)
        Me.txtPatientName.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(109, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Patient Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(31, 137)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Ward Type:"
        '
        'cboWardType
        '
        Me.cboWardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboWardType.FormattingEnabled = True
        Me.cboWardType.Location = New System.Drawing.Point(168, 129)
        Me.cboWardType.Name = "cboWardType"
        Me.cboWardType.Size = New System.Drawing.Size(147, 28)
        Me.cboWardType.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(30, 177)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(123, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Number of Days"
        '
        'txtDays
        '
        Me.txtDays.Location = New System.Drawing.Point(168, 177)
        Me.txtDays.Name = "txtDays"
        Me.txtDays.Size = New System.Drawing.Size(147, 26)
        Me.txtDays.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(427, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(256, 32)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Additional Services:"
        '
        'chkLab
        '
        Me.chkLab.AutoSize = True
        Me.chkLab.Location = New System.Drawing.Point(433, 89)
        Me.chkLab.Name = "chkLab"
        Me.chkLab.Size = New System.Drawing.Size(187, 24)
        Me.chkLab.TabIndex = 5
        Me.chkLab.Text = "Laboratory Test (150)"
        Me.chkLab.UseVisualStyleBackColor = True
        '
        'chkXray
        '
        Me.chkXray.AutoSize = True
        Me.chkXray.Location = New System.Drawing.Point(433, 137)
        Me.chkXray.Name = "chkXray"
        Me.chkXray.Size = New System.Drawing.Size(120, 24)
        Me.chkXray.TabIndex = 5
        Me.chkXray.Text = "X-Ray (100)"
        Me.chkXray.UseVisualStyleBackColor = True
        '
        'chkSurgery
        '
        Me.chkSurgery.AutoSize = True
        Me.chkSurgery.Location = New System.Drawing.Point(433, 188)
        Me.chkSurgery.Name = "chkSurgery"
        Me.chkSurgery.Size = New System.Drawing.Size(140, 24)
        Me.chkSurgery.TabIndex = 5
        Me.chkSurgery.Text = "Surgery (1000)"
        Me.chkSurgery.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(257, 241)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(196, 32)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Output Section"
        '
        'lblSubtotal
        '
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.Location = New System.Drawing.Point(30, 305)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(73, 20)
        Me.lblSubtotal.TabIndex = 7
        Me.lblSubtotal.Text = "Subtotal:"
        '
        'lblVAT
        '
        Me.lblVAT.AutoSize = True
        Me.lblVAT.Location = New System.Drawing.Point(30, 347)
        Me.lblVAT.Name = "lblVAT"
        Me.lblVAT.Size = New System.Drawing.Size(90, 20)
        Me.lblVAT.TabIndex = 7
        Me.lblVAT.Text = "VAT (12%):"
        '
        'lblFinalBill
        '
        Me.lblFinalBill.AutoSize = True
        Me.lblFinalBill.Location = New System.Drawing.Point(30, 392)
        Me.lblFinalBill.Name = "lblFinalBill"
        Me.lblFinalBill.Size = New System.Drawing.Size(71, 20)
        Me.lblFinalBill.TabIndex = 7
        Me.lblFinalBill.Text = "Final Bill:"
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Location = New System.Drawing.Point(30, 439)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(77, 20)
        Me.lblCategory.TabIndex = 7
        Me.lblCategory.Text = "Category:"
        '
        'btnCalculateBill
        '
        Me.btnCalculateBill.Location = New System.Drawing.Point(391, 500)
        Me.btnCalculateBill.Name = "btnCalculateBill"
        Me.btnCalculateBill.Size = New System.Drawing.Size(131, 43)
        Me.btnCalculateBill.TabIndex = 8
        Me.btnCalculateBill.Text = "Calculate Bill"
        Me.btnCalculateBill.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(537, 500)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(171, 43)
        Me.btnBack.TabIndex = 8
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(66, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(189, 32)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Patient Details"
        '
        'txtSubtotal
        '
        Me.txtSubtotal.BackColor = System.Drawing.Color.LightYellow
        Me.txtSubtotal.Location = New System.Drawing.Point(155, 302)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.ReadOnly = True
        Me.txtSubtotal.Size = New System.Drawing.Size(187, 26)
        Me.txtSubtotal.TabIndex = 9
        Me.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVAT
        '
        Me.txtVAT.BackColor = System.Drawing.Color.LightYellow
        Me.txtVAT.Location = New System.Drawing.Point(155, 341)
        Me.txtVAT.Name = "txtVAT"
        Me.txtVAT.ReadOnly = True
        Me.txtVAT.Size = New System.Drawing.Size(187, 26)
        Me.txtVAT.TabIndex = 9
        Me.txtVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtFinalBill
        '
        Me.txtFinalBill.BackColor = System.Drawing.Color.LightYellow
        Me.txtFinalBill.Location = New System.Drawing.Point(155, 392)
        Me.txtFinalBill.Name = "txtFinalBill"
        Me.txtFinalBill.ReadOnly = True
        Me.txtFinalBill.Size = New System.Drawing.Size(187, 26)
        Me.txtFinalBill.TabIndex = 9
        Me.txtFinalBill.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCategory
        '
        Me.txtCategory.BackColor = System.Drawing.Color.LightYellow
        Me.txtCategory.Location = New System.Drawing.Point(155, 436)
        Me.txtCategory.Name = "txtCategory"
        Me.txtCategory.ReadOnly = True
        Me.txtCategory.Size = New System.Drawing.Size(187, 26)
        Me.txtCategory.TabIndex = 9
        Me.txtCategory.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(263, 500)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(93, 37)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'HospitalBillingForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(800, 565)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.txtCategory)
        Me.Controls.Add(Me.txtFinalBill)
        Me.Controls.Add(Me.txtVAT)
        Me.Controls.Add(Me.txtSubtotal)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnCalculateBill)
        Me.Controls.Add(Me.lblCategory)
        Me.Controls.Add(Me.lblFinalBill)
        Me.Controls.Add(Me.lblVAT)
        Me.Controls.Add(Me.lblSubtotal)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.chkSurgery)
        Me.Controls.Add(Me.chkXray)
        Me.Controls.Add(Me.chkLab)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cboWardType)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtDays)
        Me.Controls.Add(Me.txtPatientName)
        Me.Name = "HospitalBillingForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "HospitalBillingForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cboWardType As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtDays As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblFinalBill As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents btnCalculateBill As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSubtotal As TextBox
    Friend WithEvents txtVAT As TextBox
    Friend WithEvents txtFinalBill As TextBox
    Friend WithEvents txtCategory As TextBox
    Friend WithEvents btnClear As Button
End Class
