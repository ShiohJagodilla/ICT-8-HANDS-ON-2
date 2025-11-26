<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        BindingSource1 = New BindingSource(components)
        Label1 = New Label()
        nxt = New Button()
        Button1 = New Button()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Showcard Gothic", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(443, 127)
        Label1.Name = "Label1"
        Label1.Size = New Size(428, 84)
        Label1.TabIndex = 0
        Label1.Text = "FRAUDOSCOPE "
        ' 
        ' nxt
        ' 
        nxt.Location = New Point(394, 214)
        nxt.Name = "nxt"
        nxt.Size = New Size(345, 42)
        nxt.TabIndex = 1
        nxt.Text = "NEXT"
        nxt.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(443, 262)
        Button1.Name = "Button1"
        Button1.Size = New Size(254, 51)
        Button1.TabIndex = 2
        Button1.Text = "CLOSE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1221, 590)
        Controls.Add(Button1)
        Controls.Add(nxt)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents Label1 As Label
    Friend WithEvents nxt As Button
    Friend WithEvents Button1 As Button

End Class
