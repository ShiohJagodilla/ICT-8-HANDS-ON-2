<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Label3 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Label4 = New Label()
        Button4 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Myanmar Text", 25.8000011F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(463, 78)
        Label1.TabIndex = 0
        Label1.Text = "WHAT'S MY ZODIAC"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Myanmar Text", 25.8000011F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(12, 87)
        Label2.Name = "Label2"
        Label2.Size = New Size(597, 78)
        Label2.TabIndex = 1
        Label2.Text = "COMPATIBILITY CHECKING"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Myanmar Text", 25.8000011F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(12, 165)
        Label3.Name = "Label3"
        Label3.Size = New Size(440, 78)
        Label3.TabIndex = 2
        Label3.Text = "ABOUT MY ZODIAC"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(481, 12)
        Button1.Name = "Button1"
        Button1.Size = New Size(313, 65)
        Button1.TabIndex = 3
        Button1.Text = "PROCEED"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(615, 91)
        Button2.Name = "Button2"
        Button2.Size = New Size(384, 74)
        Button2.TabIndex = 4
        Button2.Text = "CHECK"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(458, 171)
        Button3.Name = "Button3"
        Button3.Size = New Size(421, 77)
        Button3.TabIndex = 5
        Button3.Text = "PROCEED"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(38, 294)
        Label4.Name = "Label4"
        Label4.Size = New Size(52, 20)
        Label4.TabIndex = 6
        Label4.Text = "LOBBY"
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(570, 395)
        Button4.Name = "Button4"
        Button4.Size = New Size(218, 30)
        Button4.TabIndex = 7
        Button4.Text = "TO MENU"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1098, 569)
        Controls.Add(Button4)
        Controls.Add(Label4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Button4 As Button
End Class
