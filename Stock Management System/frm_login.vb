Imports MySql.Data.MySqlClient
Public Class frm_login
    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not dbconn() Then
            MessageBox.Show("Database connection failed. Please check your MySQL server.", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MsgBox("Are you sure you want to exit?", vbQuestion + vbYesNo, "Exit") = vbYes Then
            Application.Exit()
        Else
            Return
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = String.Empty Or txtPassword.Text = String.Empty Then
            MessageBox.Show("Warning : Required Missing Filed ?", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Else
            Try
                conn.Open()
                cmd = New MySqlCommand("SELECT * FROM users WHERE username=@username", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                Dim da As New MySqlDataAdapter
                Dim dt As New DataTable
                da.SelectCommand = cmd
                da.Fill(dt)

                If dt.Rows.Count > 0 Then
                    cmd = New MySqlCommand("SELECT * FROM users WHERE username=@username AND password=@password", conn)
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                    dr = cmd.ExecuteReader

                    If dr.Read = True Then
                        Dim name As String = dr("name").ToString
                        Dim role As String = dr("role").ToString
                        Dim pass As String = dr("password").ToString
                        Dim username As String = dr("username").ToString
                        conn.Close()
                        txtUsername.Clear()
                        txtPassword.Clear()

                        Select Case UCase(role)
                            Case "ADMIN"
                                Me.Hide()
                                frm_AdminMain.Show()
                            Case "PRODUCTION"
                                Me.Hide()
                                frm_ProductionMain.Show()
                            Case "STORE"
                                Me.Hide()
                                frm_StoreMain.Show()
                        End Select

                    Else
                        MessageBox.Show("Warning : Invalid Username or password !", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                    End If
                Else
                    MessageBox.Show("Warning : User Not Found !", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()
        End If
    End Sub
End Class