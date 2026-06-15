Public Class frmTicketUpdate
    Private Sub frmTicketUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid()
        RefreshData()
    End Sub
    Public Sub ConfigureGrid()
        dgvTicketUpdate.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTicketUpdate.MultiSelect = False
        dgvTicketUpdate.ReadOnly = False
        dgvTicketUpdate.AllowUserToAddRows = False
        dgvTicketUpdate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    Public Sub RefreshData()
        Try
            dgvTicketUpdate.DataSource = Nothing
            dgvTicketUpdate.DataSource = TicketUpdate.GetAll()
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim u As New TicketUpdate()

            ' Convert text values safely to integers where needed
            u.TicketID = Convert.ToInt32(txtTicketID.Text.Trim())
            u.UpdatedBy = Convert.ToInt32(txtUpdatedBy.Text.Trim())
            u.UpdateText = txtUpdateText.Text.Trim()

            ' Only update if UpdateID is provided (not empty)
            If Not String.IsNullOrEmpty(txtUpdateID.Text) Then
                u.UpdateID = CInt(txtUpdateID.Text)
                u.Update()
                MessageBox.Show("Ticket updated successfully")
            Else
                ' If UpdateID is empty, you could optionally create a new update
                u.Save()
                MessageBox.Show("New ticket update created successfully")
            End If

            ' Refresh grid and clear fields
            RefreshData()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearFields()
        txtUpdateID.Clear()
        txtTicketID.Clear()
        txtUpdatedBy.Clear()
        txtUpdatedBy.Clear()
    End Sub
    Private Sub dgvTicketUpdate_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTicketUpdate.SelectionChanged
        If dgvTicketUpdate.SelectedRows.Count > 0 Then
            Dim row = dgvTicketUpdate.SelectedRows(0)
            ' Map grid columns to your form fields
            txtTicketID.Text = row.Cells("TicketID").Value.ToString()
            txtUpdateID.Text = row.Cells("UpdateID").Value.ToString()
            txtUpdatedBy.Text = row.Cells("UpdatedBy").Value.ToString()
            txtUpdateText.Text = row.Cells("UpdateText").Value.ToString()
            ' Format CreatedDate as ShortDate
            If row.Cells("UpdateDate").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("UpdateDate").Value) Then
                dtpUpdatedDate.Value = Convert.ToDateTime(row.Cells("UpdateDate").Value)
                dtpUpdatedDate.Checked = True
            Else
                dtpUpdatedDate.Checked = False
            End If
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            txtTicketID.Clear()
            txtUpdateID.Clear()
            txtUpdatedBy.Clear()
            txtUpdateText.Clear()

            dtpUpdatedDate.Value = DateTime.Now
            btnNew.Visible = False
            btnSave.Visible = True
        Catch ex As Exception
            MessageBox.Show("Error  clearing form : " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Not String.IsNullOrEmpty(txtUpdateID.Text) Then
            If MessageBox.Show("Do you want to delete this update?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Try
                    Dim ticket As New TicketUpdate With {.UpdateID = CInt(txtUpdateID.Text)}
                    ticket.Delete()
                    RefreshData()
                    MessageBox.Show("Update deleted successfully")
                Catch ex As Exception
                    MessageBox.Show("Error: " & ex.Message)
                End Try
            End If
        End If
    End Sub

End Class