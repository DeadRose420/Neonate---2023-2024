Module Connection
    Public con As New System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\Desktop\neonate\project-neonate\Project Neonate (Ala Allah)\project_neonate.accdb")
    Public cmd As System.Data.OleDb.OleDbCommand
    Public dr As System.Data.OleDb.OleDbDataReader
    Public query As String
    Public ds As DataSet
    Public dt As DataTable
    Public da As OleDb.OleDbDataAdapter
    Public id As Integer
    Public selectedRow As DataGridViewRow
    Public i As Integer
End Module
