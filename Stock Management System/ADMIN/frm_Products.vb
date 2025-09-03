Imports MySql.Data.MySqlClient
Public Class frm_Products
    Private Sub btnAddGroup_Click(sender As Object, e As EventArgs) Handles btnAddGroup.Click
        frm_Group.ShowDialog()
    End Sub


    Private Sub frm_Products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        load_Group()
        load_products()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Public Sub load_Group()
        cboGroup.Items.Clear()
        Try
            conn.Open()
            cmd = New MySqlCommand("Select * from partgroup", conn)
            dr = cmd.ExecuteReader
            While dr.Read = True
                cboGroup.Items.Add(dr.GetString("groupName"))
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Sub clear()
        txtPartNo.Clear()
        txtPartName.Clear()
        txtLocation.Clear()
        cboGroup.SelectedIndex = -1
        cboUOM.SelectedIndex = -1
    End Sub

    Sub load_products()
        dgvProductList.Rows.Clear()
        Try
            conn.Open()
            cmd = New MySqlCommand("SELECT partNo,partName,partGroup,uom,location FROM products", conn)
            dr = cmd.ExecuteReader
            While dr.Read = True
                dgvProductList.Rows.Add(dgvProductList.Rows.Count + 1, dr.Item("partNo").ToString, dr.Item("partName").ToString, dr.Item("partGroup").ToString, dr.Item("uom").ToString, dr.Item("location").ToString, "Edit", "Delete")
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        clear()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtPartNo.Text = String.Empty Or txtPartName.Text = String.Empty Or txtLocation.Text = String.Empty Or cboGroup.Text = String.Empty Or cboUOM.Text = String.Empty Then
            MessageBox.Show("Warning : Required Missing Filed", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return
        Else
            Try
                conn.Open()
                cmd = New MySqlCommand("insert into products(partNo,partName,partGroup,uom,location) values(@partNo,@partName,@partGroup,@uom,@location)", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@partNo", txtPartNo.Text)
                cmd.Parameters.AddWithValue("@partName", txtPartName.Text)
                cmd.Parameters.AddWithValue("@location", txtLocation.Text)
                cmd.Parameters.AddWithValue("@partGroup", cboGroup.Text)
                cmd.Parameters.AddWithValue("@uom", cboUOM.Text)
                i = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MessageBox.Show("Product Created Successfully", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else
                    MessageBox.Show("Product Created Failed", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()
            clear()
            load_products()
        End If

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        dgvProductList.Rows.Clear()
        Try
            conn.Open()
            cmd = New MySqlCommand("SELECT partNo,partName,partGroup,uom,location FROM products where partNo like '%" & txtSearch.Text & "%' or partName like '%" & txtSearch.Text & "%' or location like '%" & txtSearch.Text & "%' ", conn)
            dr = cmd.ExecuteReader
            While dr.Read = True
                dgvProductList.Rows.Add(dgvProductList.Rows.Count + 1, dr.Item("partNo").ToString, dr.Item("partName").ToString, dr.Item("partGroup").ToString, dr.Item("uom").ToString, dr.Item("location").ToString, "Edit", "Delete")
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Private Sub dgvProductList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductList.CellContentClick
        Dim colName As String = dgvProductList.Columns(e.ColumnIndex).Name
        If colName = "dgvColEdit" Then
            Try
                conn.Open()
                cmd = New MySqlCommand("update products set partName=@partName, partGroup=@partGroup, uom=@uom, location=@location where partNo=@partNo", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@partName", dgvProductList.CurrentRow.Cells(2).Value.ToString)
                cmd.Parameters.AddWithValue("@location", dgvProductList.CurrentRow.Cells(5).Value.ToString)
                cmd.Parameters.AddWithValue("@partGroup", dgvProductList.CurrentRow.Cells(3).Value.ToString)
                cmd.Parameters.AddWithValue("@uom", dgvProductList.CurrentRow.Cells(4).Value.ToString)
                cmd.Parameters.AddWithValue("@partNo", dgvProductList.CurrentRow.Cells(1).Value.ToString)
                i = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MessageBox.Show("Product Update Success", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else
                    MessageBox.Show("Product Updated Failed", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()
            load_products()

        End If

        If colName = "dgvColDelete" Then
            If MsgBox("Are You Sure Delete This Product ?", vbQuestion + vbYesNo) = vbYes Then
                Try
                    conn.Open()
                    cmd = New MySqlCommand("delete from products where partNo=@partNo", conn)
                    cmd.Parameters.Clear()

                    cmd.Parameters.AddWithValue("@partNo", dgvProductList.CurrentRow.Cells(1).Value.ToString)
                    i = cmd.ExecuteNonQuery()
                    If i > 0 Then
                        MessageBox.Show("Product Deleted Success", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Else
                        MessageBox.Show("Product Delete Failed", pro_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
                conn.Close()
                load_products()
            Else
                Return
            End If
        End If
    End Sub
End Class