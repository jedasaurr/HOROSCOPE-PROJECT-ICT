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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Label1.Font = New Font("Imprint MT Shadow", 36F, FontStyle.Bold)
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(431, 39)
        Label1.Margin = New Padding(10, 0, 10, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(533, 71)
        Label1.TabIndex = 0
        Label1.Text = "FRAUDOSCOPE"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Navy
        Button1.ForeColor = Color.White
        Button1.Location = New Point(59, 39)
        Button1.Name = "Button1"
        Button1.Size = New Size(359, 150)
        Button1.TabIndex = 1
        Button1.Text = "TO LOBBY"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Navy
        Button2.ForeColor = Color.White
        Button2.Location = New Point(977, 39)
        Button2.Name = "Button2"
        Button2.Size = New Size(359, 150)
        Button2.TabIndex = 2
        Button2.Text = "CLOSE APP"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Navy
        Label2.ForeColor = Color.Gray
        Label2.Location = New Point(1, 533)
        Label2.Name = "Label2"
        Label2.Size = New Size(455, 47)
        Label2.TabIndex = 3
        Label2.Text = "DON'T CLICK!111!!!!!!!"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(26F, 47F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1430, 577)
        Controls.Add(Label2)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Font = New Font("Imprint MT Shadow", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(10, 7, 10, 7)
        Name = "Form1"
        Text = "MENU PAGE"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label2 As Label

End Class
