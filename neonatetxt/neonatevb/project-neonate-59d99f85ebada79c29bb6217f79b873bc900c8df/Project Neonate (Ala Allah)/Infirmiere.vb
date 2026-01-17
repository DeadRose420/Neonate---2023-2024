Public Class Infirmiere
    Private Sub Infirmiere_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetAllInf()
        GetAllPoste()
    End Sub

    Public Sub GetAllInf()
        dt = New DataTable
        con.Open()

        query = "SELECT * FROM Infirmiere"
        cmd = New System.Data.OleDb.OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        dt.Load(dr)
        DataGridViewAll.DataSource = dt

        con.Close()
    End Sub

    Public Sub GetAllPoste()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Poste"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Poste")
        cmbPosCod.DataSource = ds.Tables("Poste")
        cmbPosCod.DisplayMember = "PosDes"
        cmbPosCod.ValueMember = "PosCod"

        con.Close()
    End Sub

    Public Sub ClearFields()
        txtID.Clear()
        txtFirstName.Clear()
        txtLastName.Clear()
        For i = 0 To DataGridViewAll.RowCount - 1
            DataGridViewAll.Rows(i).Selected = False
        Next
    End Sub

    Private Sub DataGridViewAll_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewAll.CellClick
        txtID.Text = DataGridViewAll.CurrentRow.Cells(0).Value
        txtFirstName.Text = DataGridViewAll.CurrentRow.Cells(1).Value
        txtLastName.Text = DataGridViewAll.CurrentRow.Cells(2).Value
        cmbPosCod.SelectedValue = DataGridViewAll.CurrentRow.Cells(3).Value
    End Sub

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        Try
            If Not String.IsNullOrEmpty(txtFirstName.Text) Then
                con.Open()

                query = "INSERT INTO Infirmiere ([InfNom], [InfPre], [#PosCod]) VALUES ('" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & cmbPosCod.SelectedValue.ToString() & "')"
                cmd = New System.Data.OleDb.OleDbCommand(query, con)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Added New Record.", caption:=":)")

                con.Close()
                GetAllInf()
                ClearFields()
            Else
                MessageBox.Show("Please enter valid input!", caption:=":(")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If Not String.IsNullOrEmpty(txtID.Text) Then
                con.Open()

                query = "DELETE FROM Infirmiere WHERE InfCod = " + txtID.Text
                cmd = New System.Data.OleDb.OleDbCommand(query, con)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Record Deleted.", caption:=":)")

                con.Close()
                GetAllInf()
                ClearFields()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If Not String.IsNullOrEmpty(txtID.Text) Then
                con.Open()

                query = "UPDATE Infirmiere SET InfNom = '" & txtFirstName.Text & "', " & "InfPre = '" & txtLastName.Text & "', " & "#PosCod = '" & cmbPosCod.SelectedValue.ToString() & "WHERE InfCod = '" & txtID.Text
                cmd = New System.Data.OleDb.OleDbCommand(query, con)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Record Updated.", caption:=":)")

                con.Close()
                GetAllInf()
                ClearFields()
            Else
                MessageBox.Show("Please enter valid input!", caption:=":(")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Hide()
        Permanent.Show()

    End Sub

    Private Sub DataGridViewAll_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewAll.CellContentClick

    End Sub
End Class
