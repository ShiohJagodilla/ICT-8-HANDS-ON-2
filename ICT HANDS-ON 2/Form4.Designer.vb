<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Label1 = New Label()
        Label2 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        Button1 = New Button()
        Label3 = New Label()
        Button2 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Symbol", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(25, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(408, 41)
        Label1.TabIndex = 0
        Label1.Text = "ENTER PERSON 1'S ZODIAC"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Symbol", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(861, 47)
        Label2.Name = "Label2"
        Label2.Size = New Size(408, 41)
        Label2.TabIndex = 1
        Label2.Text = "ENTER PERSON 2'S ZODIAC"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(25, 106)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(327, 27)
        TextBox1.TabIndex = 2
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(942, 106)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(327, 27)
        TextBox2.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI Symbol", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(445, 162)
        Button1.Name = "Button1"
        Button1.Size = New Size(422, 56)
        Button1.TabIndex = 4
        Button1.Text = "CHECK COMPATIBILITY"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(12, 238)
        Label3.Name = "Label3"
        Label3.Size = New Size(414, 291)
        Label3.TabIndex = 5
        Label3.Text = "RED - COMPATIBILITY     ORANGE - MEDIUM COMPATIBILITY     YELLOW - LIKELY     GREEN - GUARANTEED     PURPLE - NO CHANCE"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(580, 432)
        Button2.Name = "Button2"
        Button2.Size = New Size(208, 58)
        Button2.TabIndex = 6
        Button2.Text = "BACK TO LOBBY"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1317, 574)
        Controls.Add(Button2)
        Controls.Add(Label3)
        Controls.Add(Button1)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form4"
        Text = "Form4"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Button2 As Button
End Class
