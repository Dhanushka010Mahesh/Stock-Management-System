Imports MySql.Data.MySqlClient
Public Class form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub

    Sub clear()
        txtName.Clear()
        txtUserName.Clear()
        txtPassword.Clear()
        cboRole.SelectedIndex = -1
        txtName.Focus()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Try
            conn.Open()
            cmd = New MySqlCommand("INSERT INTO users (name,username,password,role) VALUES (@name,@username,@password,@role)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@username", txtUserName.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)
            cmd.Parameters.AddWithValue("@role", cboRole.Text)

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MessageBox.Show("User Registered Successfully", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Information)

            Else
                MessageBox.Show("User Registration Failed", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
        clear()
    End Sub
End Class
