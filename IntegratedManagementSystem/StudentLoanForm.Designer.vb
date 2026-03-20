<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StudentLoanForm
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtStudentName = New System.Windows.Forms.TextBox()
        Me.txtGPA = New System.Windows.Forms.TextBox()
        Me.txtIncome = New System.Windows.Forms.TextBox()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtMonthlyRepayment = New System.Windows.Forms.TextBox()
        Me.txtTotalRepayment = New System.Windows.Forms.TextBox()
        Me.btnCheckEligibility = New System.Windows.Forms.Button()
        Me.btnRepayment = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(1, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(126, 35)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student Name:"
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(12, 115)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(115, 35)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "GPA:"
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(1, 166)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 35)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Family Income:"
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(1, 222)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(126, 35)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Loan Amount:"
        '
        'txtStudentName
        '
        Me.txtStudentName.Location = New System.Drawing.Point(147, 67)
        Me.txtStudentName.Name = "txtStudentName"
        Me.txtStudentName.Size = New System.Drawing.Size(189, 26)
        Me.txtStudentName.TabIndex = 1
        '
        'txtGPA
        '
        Me.txtGPA.Location = New System.Drawing.Point(147, 115)
        Me.txtGPA.Name = "txtGPA"
        Me.txtGPA.Size = New System.Drawing.Size(189, 26)
        Me.txtGPA.TabIndex = 1
        '
        'txtIncome
        '
        Me.txtIncome.Location = New System.Drawing.Point(147, 166)
        Me.txtIncome.Name = "txtIncome"
        Me.txtIncome.Size = New System.Drawing.Size(189, 26)
        Me.txtIncome.TabIndex = 1
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.Location = New System.Drawing.Point(147, 219)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(189, 26)
        Me.txtLoanAmount.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(568, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(196, 32)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Output Section"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(57, 18)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(208, 32)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Students Details"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(430, 67)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(150, 20)
        Me.Label7.TabIndex = 3
        Me.Label7.Text = "Monthly Repayment"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(430, 121)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(130, 20)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Total Repayment"
        '
        'txtMonthlyRepayment
        '
        Me.txtMonthlyRepayment.BackColor = System.Drawing.Color.LightYellow
        Me.txtMonthlyRepayment.ForeColor = System.Drawing.Color.Black
        Me.txtMonthlyRepayment.Location = New System.Drawing.Point(596, 64)
        Me.txtMonthlyRepayment.Name = "txtMonthlyRepayment"
        Me.txtMonthlyRepayment.ReadOnly = True
        Me.txtMonthlyRepayment.Size = New System.Drawing.Size(190, 26)
        Me.txtMonthlyRepayment.TabIndex = 4
        '
        'txtTotalRepayment
        '
        Me.txtTotalRepayment.BackColor = System.Drawing.Color.LightYellow
        Me.txtTotalRepayment.ForeColor = System.Drawing.Color.Black
        Me.txtTotalRepayment.Location = New System.Drawing.Point(596, 121)
        Me.txtTotalRepayment.Name = "txtTotalRepayment"
        Me.txtTotalRepayment.ReadOnly = True
        Me.txtTotalRepayment.Size = New System.Drawing.Size(190, 26)
        Me.txtTotalRepayment.TabIndex = 4
        '
        'btnCheckEligibility
        '
        Me.btnCheckEligibility.Location = New System.Drawing.Point(147, 296)
        Me.btnCheckEligibility.Name = "btnCheckEligibility"
        Me.btnCheckEligibility.Size = New System.Drawing.Size(156, 34)
        Me.btnCheckEligibility.TabIndex = 5
        Me.btnCheckEligibility.Text = "Check Eligibility"
        Me.btnCheckEligibility.UseVisualStyleBackColor = True
        '
        'btnRepayment
        '
        Me.btnRepayment.Location = New System.Drawing.Point(350, 296)
        Me.btnRepayment.Name = "btnRepayment"
        Me.btnRepayment.Size = New System.Drawing.Size(182, 34)
        Me.btnRepayment.TabIndex = 5
        Me.btnRepayment.Text = "Calculate Repayment"
        Me.btnRepayment.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(574, 296)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(172, 34)
        Me.btnBack.TabIndex = 5
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(387, 222)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(115, 35)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'StudentLoanForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(896, 382)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnRepayment)
        Me.Controls.Add(Me.btnCheckEligibility)
        Me.Controls.Add(Me.txtTotalRepayment)
        Me.Controls.Add(Me.txtMonthlyRepayment)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtLoanAmount)
        Me.Controls.Add(Me.txtIncome)
        Me.Controls.Add(Me.txtGPA)
        Me.Controls.Add(Me.txtStudentName)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "StudentLoanForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "StudentLoanForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtMonthlyRepayment As TextBox
    Friend WithEvents txtTotalRepayment As TextBox
    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents btnClear As Button
    Public WithEvents btnRepayment As Button
End Class
