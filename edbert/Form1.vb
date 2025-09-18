Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim computer As String = ""
        Dim radio As String = ""
        Dim hobbies As String = ""

        ' --- Check selected radio button ---
        If Male.Checked Then
            radio = Male.Text
        ElseIf Female.Checked Then
            radio = Female.Text
        Else
            MessageBox.Show("Please select a radio button", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- Check selected item in ComboBox ---
        If (ComboBox1.SelectedIndex) <> -1 Then
            computer = ComboBox1.SelectedItem.ToString()
        Else
            MessageBox.Show("Please select a computer from the combo box", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Dim selectedHobbies As New List(Of String)

        If CheckBox1.Checked Then selectedHobbies.Add(CheckBox1.Text)
        If CheckBox2.Checked Then selectedHobbies.Add(CheckBox2.Text)
        If CheckBox3.Checked Then selectedHobbies.Add(CheckBox3.Text)

        If selectedHobbies.Count > 0 Then
            hobbies = String.Join(", ", selectedHobbies)
        Else
            ' Auto-run logic when user selects no hobbies
            hobbies = "No hobbies selected"
        End If

        ' --- Display results ---
        Label1.Text = computer
        Label2.Text = radio
        Label3.Text = hobbies
    End Sub
End Class
