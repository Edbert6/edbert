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
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        ComboBox1 = New ComboBox()
        GroupBox1 = New GroupBox()
        Female = New RadioButton()
        Male = New RadioButton()
        Button2 = New Button()
        CheckBox3 = New CheckBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.BackColor = Color.Black
        CheckBox1.Location = New Point(376, 243)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(59, 19)
        CheckBox1.TabIndex = 0
        CheckBox1.Text = "Sports"
        CheckBox1.UseVisualStyleBackColor = False
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.BackColor = Color.Black
        CheckBox2.Location = New Point(292, 243)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(59, 19)
        CheckBox2.TabIndex = 1
        CheckBox2.Text = "Eating"
        CheckBox2.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"BSIT", "BSHRM ", "BSA ", "BEED ", "BSED", "BSBA", "BSMT", "BSCE"})
        ComboBox1.Location = New Point(288, 111)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(249, 23)
        ComboBox1.TabIndex = 2
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Tomato
        GroupBox1.Controls.Add(Female)
        GroupBox1.Controls.Add(Male)
        GroupBox1.Location = New Point(293, 140)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(237, 97)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' Female
        ' 
        Female.AutoSize = True
        Female.Location = New Point(6, 58)
        Female.Name = "Female"
        Female.Size = New Size(63, 19)
        Female.TabIndex = 4
        Female.TabStop = True
        Female.Text = "Female"
        Female.UseVisualStyleBackColor = True
        ' 
        ' Male
        ' 
        Male.AutoSize = True
        Male.ForeColor = SystemColors.Info
        Male.Location = New Point(6, 22)
        Male.Name = "Male"
        Male.Size = New Size(51, 19)
        Male.TabIndex = 0
        Male.TabStop = True
        Male.Text = "Male"
        Male.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.GrayText
        Button2.Location = New Point(334, 268)
        Button2.Name = "Button2"
        Button2.Size = New Size(123, 27)
        Button2.TabIndex = 5
        Button2.Text = "ShowResult"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.BackColor = Color.Black
        CheckBox3.Location = New Point(471, 243)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(58, 19)
        CheckBox3.TabIndex = 6
        CheckBox3.Text = "Music"
        CheckBox3.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.ControlDarkDark
        Label1.Location = New Point(271, 312)
        Label1.Name = "Label1"
        Label1.Size = New Size(41, 15)
        Label1.TabIndex = 7
        Label1.Text = "Label1"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ControlDarkDark
        Label2.Location = New Point(376, 312)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 15)
        Label2.TabIndex = 8
        Label2.Text = "Label2"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = SystemColors.ControlDarkDark
        Label3.Location = New Point(471, 312)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 15)
        Label3.TabIndex = 9
        Label3.Text = "Label3"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RosyBrown
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(CheckBox3)
        Controls.Add(Button2)
        Controls.Add(GroupBox1)
        Controls.Add(ComboBox1)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        ForeColor = SystemColors.ButtonFace
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Female As RadioButton
    Friend WithEvents Male As RadioButton
    Friend WithEvents Button2 As Button
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label

End Class
