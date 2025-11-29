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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(0), CByte(64), CByte(64))
        Label1.Font = New Font("Stencil", 32F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ActiveCaption
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(550, 64)
        Label1.TabIndex = 0
        Label1.Text = "WHAT'S MY ZODIAC?"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(0), CByte(64), CByte(64))
        Label2.Font = New Font("Stencil", 32F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ActiveCaption
        Label2.Location = New Point(698, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(708, 64)
        Label2.TabIndex = 1
        Label2.Text = "COMPATIBILITY CHECKER"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = SystemColors.ActiveCaption
        Label3.Location = New Point(912, 222)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 20)
        Label3.TabIndex = 2
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaption
        Button1.Font = New Font("SuperFrench", 19.8000011F, FontStyle.Bold)
        Button1.Location = New Point(102, 76)
        Button1.Name = "Button1"
        Button1.Size = New Size(355, 79)
        Button1.TabIndex = 3
        Button1.Text = "GO NOW!"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ActiveCaption
        Button2.Font = New Font("SuperFrench", 19.8000011F, FontStyle.Bold)
        Button2.Location = New Point(912, 76)
        Button2.Name = "Button2"
        Button2.Size = New Size(355, 79)
        Button2.TabIndex = 4
        Button2.Text = "CHECK IT OUT!"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = SystemColors.ActiveCaption
        Button3.Font = New Font("Segoe UI Emoji", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(903, 492)
        Button3.Name = "Button3"
        Button3.Size = New Size(503, 82)
        Button3.TabIndex = 5
        Button3.Text = "AUTHORS"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = SystemColors.ActiveCaption
        Button4.Font = New Font("Segoe UI Emoji", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(21, 492)
        Button4.Name = "Button4"
        Button4.Size = New Size(503, 82)
        Button4.TabIndex = 6
        Button4.Text = "TO MENU"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = SystemColors.ActiveCaption
        Button5.Font = New Font("RomanT", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button5.Location = New Point(21, 492)
        Button5.Name = "Button5"
        Button5.Size = New Size(31, 82)
        Button5.TabIndex = 7
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1418, 586)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "LOBBY"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
End Class
