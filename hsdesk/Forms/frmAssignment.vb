Public Class frmAssignment
    Private Sub frmAssignment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid()
        RefreshGrid()
    End Sub
    Private Sub configureGrid()
        dgvTicketAssignment.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTicketAssignment.MultiSelect = False
        dgvTicketAssignment.ReadOnly = True '
        dgvTicketAssignment.AllowUserToAddRows = False
        dgvTicketAssignment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.Fill
    End Sub
    Public Sub refreshGrid()
        Try
            dgvTicketAssignment.DataSource = Nothing
            dgvTicketAssignment.DataSource = TicketAssignment.GetAll()
        Catch ex As Exception
            MessageBox.Show("Failed to load ticket assignment" & ex.Message)
        End Try
    End Sub
    Private Sub dgvTicketAssignment_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTicketAssignment.SelectionChanged
        If dgvTicketAssignment.SelectedRows.Count > 0 Then
            Dim rows = dgvTicketAssignment.SelectedRows(0)
            txtAsignmentID.Text = rows.Cells("TicketID").Value.ToString()
            txtAssignedTo.Text = rows.Cells("AssignedTo").Value.ToString()
            txtTicketID.Text = rows.Cells("TicketID").Value.ToString()
            If rows.Cells("AssignedDate").Value IsNot Nothing AndAlso Not IsDBNull(rows.Cells("AssignedDate").Value) Then
                dtpAssignedDate.Value = Convert.ToDateTime(rows.Cells("AssignedDate").Value).ToShortDateString()
            Else
                dtpAssignedDate.Text = String.Empty
            End If

        End If

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrEmpty("txtAsignmentID.Text") Then Return
        If MessageBox.Show("Delete this Assignment  ?", "Confirm", MessageBoxButtons.OK) Then
            Try
                Dim assignment As New TicketAssignment With {.AssignmentID = CInt(txtAsignmentID.Text())}
                assignment.Delete()
                refreshGrid()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Restrictions", MessageBoxButtons.OK)
            End Try
        End If

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Try
                Dim u As New TicketAssignment
                u.AssignedTo = txtAssignedTo.Text.Trim()
                If String.IsNullOrEmpty(txtAsignmentID.Text) Then
                    u.Save()
                    MessageBox.Show("Assignment Saved Successfully")
                Else
                    u.AssignmentID = CInt(txtAsignmentID.Text)
                    u.Update()
                    MessageBox.Show("Assignment updated successfully")
                End If
            Catch ex As Exception
                MessageBox.Show("Error" & ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)

        End Try
    End Sub

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Try
            txtTicketID.Clear()
            txtAsignmentID.Clear()
            txtAssignedTo.Clear()
            dtpAssignedDate.Value = DateTime.Now
            BtnNew.Visible = False
            btnSave.Visible = True
        Catch ex As Exception
            MessageBox.Show("Error  clearing form : " & ex.Message)
        End Try
    End Sub
End Class