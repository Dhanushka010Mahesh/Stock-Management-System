Imports MySql.Data.MySqlClient

Public Class frm_Group
    Private Sub frm_Group_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            conn.Open()
            cmd = New MySqlCommand("insert into partgroup(groupName) values(@partgroup)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@partgroup", txtGroupName.Text)
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("New Group Save Seccess !", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("New Group Save Faild", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            txtGroupName.Clear()
            txtGroupName.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
        frm_Products.load_Group()

    End Sub
End Class