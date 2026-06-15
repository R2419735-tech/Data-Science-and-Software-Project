Public Class Categoryvb
    Private Sub Categoryvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid()
        RefreshData()
    End Sub
    Private Sub ConfigureGrid()
        dgvCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCategory.MultiSelect = False
        dgvCategory.ReadOnly = True
        dgvCategory.AllowUserToAddRows = False
        dgvCategory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.Fill
    End Sub
    Private Sub RefreshData()
        Try
            dgvCategory.DataSource = Nothing
            dgvCategory.DataSource = TicketCategory.GetAll()
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub
End Class