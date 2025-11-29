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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Label1 = New Label()
        Label2 = New Label()
        ComboBox1 = New ComboBox()
        ComboBox2 = New ComboBox()
        Label3 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Font = New Font("Stencil", 24.2F, FontStyle.Bold)
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(12, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(517, 48)
        Label1.TabIndex = 0
        Label1.Text = "ENTER PERSON'S ZODIAC"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Font = New Font("Stencil", 24.2F, FontStyle.Bold)
        Label2.ForeColor = Color.Red
        Label2.Location = New Point(880, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(517, 48)
        Label2.TabIndex = 1
        Label2.Text = "ENTER PERSON'S ZODIAC"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(12, 127)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(394, 28)
        ComboBox1.TabIndex = 2
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(1003, 127)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(394, 28)
        ComboBox2.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("RomanT", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(264, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(895, 67)
        Label3.TabIndex = 4
        Label3.Text = "THE COMPATIBILITY CHECKER"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("SansSerif", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Button1.Location = New Point(535, 101)
        Button1.Name = "Button1"
        Button1.Size = New Size(339, 54)
        Button1.TabIndex = 5
        Button1.Text = "MATCH"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("SansSerif", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Button2.Location = New Point(12, 520)
        Button2.Name = "Button2"
        Button2.Size = New Size(339, 54)
        Button2.TabIndex = 6
        Button2.Text = "MY ZODIAC"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("SansSerif", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Button3.Location = New Point(1058, 520)
        Button3.Name = "Button3"
        Button3.Size = New Size(339, 54)
        Button3.TabIndex = 7
        Button3.Text = "LOBBY"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1409, 586)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(ComboBox2)
        Controls.Add(ComboBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form4"
        Text = "Form4"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
