Public Class Nouveau_Ne
    Private Sub Nouveau_Ne_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetAllData()
        GetAllNouveau_Ne()
    End Sub

    ' Reset All fields
    Public Sub ClearFields()
        txtID.Clear()
        txtFirstName.Clear()
        txtLastName.Clear()
        DateTimeNou.Value = Now()
        txtTypeSang.Clear()
        rbFemale.Checked = False
        rbMale.Checked = False
        For i = 0 To DataGridViewAll.RowCount - 1
            DataGridViewAll.Rows(i).Selected = False
        Next
    End Sub

    Private Sub GetAllData()
        GetAllRue()
        GetAllPere()
        GetAllMere()
        GetAllNat()
    End Sub

    Private Sub DataGridViewAll_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewAll.CellClick
        Try
            If DataGridViewAll.CurrentRow.Cells(5).Value = "m" Then
                rbMale.Checked = True
            Else
                rbFemale.Checked = True
            End If

            txtID.Text = DataGridViewAll.CurrentRow.Cells(0).Value
            txtFirstName.Text = DataGridViewAll.CurrentRow.Cells(1).Value
            txtLastName.Text = DataGridViewAll.CurrentRow.Cells(2).Value
            DateTimeNou.Value = DataGridViewAll.CurrentRow.Cells(3).Value
            txtTypeSang.Text = DataGridViewAll.CurrentRow.Cells(4).Value
            cmbRuCd.SelectedValue = DataGridViewAll.CurrentRow.Cells(6).Value
            cmbCdPere.SelectedValue = DataGridViewAll.CurrentRow.Cells(7).Value
            cmbCdMere.SelectedValue = DataGridViewAll.CurrentRow.Cells(8).Value
            cmbNat.SelectedValue = DataGridViewAll.CurrentRow.Cells(9).Value

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Get all
    Public Sub GetAllNouveau_Ne()
        dt = New DataTable
        con.Open()

        query = "SELECT * FROM Nouveau_Ne"
        cmd = New System.Data.OleDb.OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        dt.Load(dr)
        DataGridViewAll.DataSource = dt

        con.Close()
    End Sub

    Public Sub GetAllRue()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Rue"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Rue")
        cmbRuCd.DataSource = ds.Tables("Rue")
        cmbRuCd.DisplayMember = "RuNom"
        cmbRuCd.ValueMember = "RuCod"

        con.Close()
    End Sub

    Public Sub GetAllPere()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Parent Where ParSex = 'm'"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Parent")
        cmbCdPere.DataSource = ds.Tables("Parent")
        cmbCdPere.DisplayMember = "ParNom"
        cmbCdPere.ValueMember = "ParCod"

        con.Close()
    End Sub

    Public Sub GetAllMere()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Parent Where ParSex = 'f'"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Parent")
        cmbCdMere.DataSource = ds.Tables("Parent")
        cmbCdMere.DisplayMember = "ParNom"
        cmbCdMere.ValueMember = "ParCod"

        con.Close()
    End Sub

    Public Sub GetAllNat()
        ds = New DataSet
        con.Open()

        query = "SELECT * FROM Nationalite"
        da = New OleDb.OleDbDataAdapter(query, con)
        da.Fill(ds, "Nationalite")
        cmbNat.DataSource = ds.Tables("Nationalite")
        cmbNat.DisplayMember = "NatNom"
        cmbNat.ValueMember = "NatCod"

        con.Close()
    End Sub

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        Dim gender As String
        If rbMale.Checked Then
            gender = "m"
        Else
            gender = "f"
        End If

        Try
            If Not String.IsNullOrEmpty(txtFirstName.Text) Then
                con.Open()

                query = "INSERT INTO Nouveau_Ne ([NouNeNom], [NouNePre], [NouNeDatNai], [NouNeTypSan], [NouNeSex], [#RuCod], [#ParCodPer], [#ParCodMer], [#NatCod]) VALUES ('" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & DateTimeNou.Value.Date & "', '" & txtTypeSang.Text & "','" & gender & "','" & cmbRuCd.SelectedValue & "','" & cmbCdPere.SelectedValue & "','" & cmbCdMere.SelectedValue & "','" & cmbNat.SelectedValue & "')"
                cmd = New System.Data.OleDb.OleDbCommand(query, con)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Added New Record.", caption:=":)")

                con.Close()
                GetAllNouveau_Ne()
                ClearFields()
            Else
                MessageBox.Show("Please enter valid input!", caption:=":(")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If Not String.IsNullOrEmpty(txtID.Text) Then
                con.Open()

                query = "DELETE FROM Nouveau_Ne WHERE NouNeCod = " + txtID.Text
                cmd = New System.Data.OleDb.OleDbCommand(query, con)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Record Deleted.", caption:=":)")

                con.Close()
                GetAllNouveau_Ne()
                ClearFields()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim gender As String
        If rbMale.Checked Then
            gender = "m"
        Else
            gender = "f"
        End If

        Try
            If Not String.IsNullOrEmpty(txtID.Text) Then
                con.Open()

                query = "UPDATE Nouveau_Ne SET NouNeNom = '" & txtFirstName.Text & "', " &
                      "NouNePre = '" & txtLastName.Text & "', " &
                      "NouNeDatNai = '" & DateTimeNou.Value.Date & "', " &
                      "NouNeTypSan = '" & txtTypeSang.Text & "', " &
                      "NouNeSex = '" & gender & "', " &
                      "#RuCod = '" & cmbRuCd.SelectedValue.ToString() & "', " &
                      "#ParCodPer = '" & cmbCdPere.SelectedValue.ToString() & "', " &
                      "#ParCodMer = '" & cmbCdMere.SelectedValue.ToString() & "', " &
                      "#NatCod = '" & cmbNat.SelectedValue.ToString() & "' " &
                      "WHERE NouNeCod = " & txtID.Text
                cmd.ExecuteNonQuery()
                MessageBox.Show("Record Updated.", caption:=":)")

                con.Close()
                GetAllNouveau_Ne()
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
End Class
