Imports MySql.Data.MySqlClient
Public Class frm_ManageStock
    Private Sub frm_ManageStock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class