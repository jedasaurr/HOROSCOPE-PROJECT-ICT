<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        DateTimePicker1 = New DateTimePicker()
        Label1 = New Label()
        CheckZodiac = New Button()
        Button2 = New Button()
        Button3 = New Button()
        SuspendLayout()
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateTimePicker1.Location = New Point(436, 78)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(540, 34)
        DateTimePicker1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Stencil", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(348, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(713, 56)
        Label1.TabIndex = 1
        Label1.Text = "ENTER YOUR BIRTHDAY HERE"
        ' 
        ' CheckZodiac
        ' 
        CheckZodiac.Font = New Font("Sitka Small", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckZodiac.Location = New Point(497, 128)
        CheckZodiac.Name = "CheckZodiac"
        CheckZodiac.Size = New Size(416, 65)
        CheckZodiac.TabIndex = 2
        CheckZodiac.Text = "CHECK MY SIGN"
        CheckZodiac.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold)
        Button2.Location = New Point(12, 517)
        Button2.Name = "Button2"
        Button2.Size = New Size(529, 60)
        Button2.TabIndex = 3
        Button2.Text = "BACK TO LOBBY"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold)
        Button3.Location = New Point(871, 517)
        Button3.Name = "Button3"
        Button3.Size = New Size(529, 60)
        Button3.TabIndex = 4
        Button3.Text = "TO COMPATIBILITY CHECKER"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1412, 589)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(CheckZodiac)
        Controls.Add(Label1)
        Controls.Add(DateTimePicker1)
        Name = "Form3"
        Text = "Form3"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents CheckZodiac As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
