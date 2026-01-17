Public Class Medecin
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
    End Sub
    Public Sub GetAllDoc()
        dt = New DataTable
        con.Open()

        query = "SELECT * FROM Medecin"
        cmd = New System.Data.OleDb.OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        dt.Load(dr)
        DataGridViewAll.DataSource = dt

        con.Close()
    End Sub
    Public Sub ClearFields()
        txtID.Clear()
        txtFirstName.Clear()

        For i = 0 To DataGridViewAll.RowCount - 1
            DataGridViewAll.Rows(i).Selected = False
        Next
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Hide()
        Permanent.Show()
    End Sub

    Private Sub Medecin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetAllDoc()
        GetAllSpec()
    End Sub
    Public Sub GetAllSpec()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Specialisation"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Specialisation")
        cmbSpeCod.DataSource = ds.Tables("Specialisation")
        cmbSpeCod.DisplayMember = "SpeNom"
        cmbSpeCod.ValueMember = "SpeCod"

        con.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSpeCod.SelectedIndexChanged

    End Sub

    Private Sub txtID_TextChanged(sender As Object, e As EventArgs) Handles txtID.TextChanged

    End Sub

    Private Sub DataGridViewAll_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewAll.CellClick
        txtID.Text = DataGridViewAll.CurrentRow.Cells(0).Value
        txtFirstName.Text = DataGridViewAll.CurrentRow.Cells(1).Value
        cmbSpeCod.SelectedValue = DataGridViewAll.CurrentRow.Cells(2).Value


    End Sub
End Class