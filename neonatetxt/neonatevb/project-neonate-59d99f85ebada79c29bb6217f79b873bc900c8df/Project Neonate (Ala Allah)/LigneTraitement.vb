Public Class LigneTraitement
    Private Sub LigneTraitement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetAllInf()
        GetAllLigTrait()
        GetAllTrait()

    End Sub
    Public Sub ClearFields()
        txtID.Clear()
        txtHeure.Clear()
        txtRqInf.Clear()

        For i = 0 To DataGridViewAll.RowCount - 1
            DataGridViewAll.Rows(i).Selected = False
        Next
    End Sub
    Public Sub GetAllLigTrait()
        dt = New DataTable
        con.Open()

        query = "SELECT * FROM Ligne_Traitement"
        cmd = New System.Data.OleDb.OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        dt.Load(dr)
        DataGridViewAll.DataSource = dt

        con.Close()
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
    Public Sub GetAllTrait()
        dt = New DataTable
        con.Open()

        query = "SELECT * FROM Traitement"
        cmd = New System.Data.OleDb.OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        dt.Load(dr)
        DataGridViewAll.DataSource = dt

        con.Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

    End Sub

    Private Sub DataGridViewAll_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewAll.CellClick
        txtID.Text = DataGridViewAll.CurrentRow.Cells(0).Value
        txtHeure.Text = DataGridViewAll.CurrentRow.Cells(1).Value
        txtRqInf.Text = DataGridViewAll.CurrentRow.Cells(2).Value
        cmbTraitCod.SelectedValue = DataGridViewAll.CurrentRow.Cells(3).Value
        cmbInfCod.SelectedValue = DataGridViewAll.CurrentRow.Cells(4).Value
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Hide()
        Movement.Show()
    End Sub
End Class