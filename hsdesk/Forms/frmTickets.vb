
Imports System.Data.SqlClient
Public Class frmTickets
    Private Sub ConfigureGrid()
        dgvticketManagement.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvticketManagement.MultiSelect = False
        dgvticketManagement.ReadOnly = True
        dgvticketManagement.AllowUserToAddRows = False
        dgvticketManagement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub frmTicket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid() ' Sets up columns and selection mode
        refreshData()   ' Fetches and displays the tickets
        BtnSave.Visible = False ' Hides the save button initially
        cmbPriority.Items.Clear()
        cmbPriority.Items.Add("Low")
        cmbPriority.Items.Add("Medium")
        cmbPriority.Items.Add("High")
        ' Optional: set default selection
        cmbPriority.SelectedIndex = 0   ' selects "Low"
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Open")
        cmbStatus.Items.Add("In Progress")
        cmbStatus.Items.Add("Closed")
    End Sub

    Private Sub refreshData()
        Try
            ' Clear existing data and bind the list from the database
            dgvticketManagement.DataSource = Nothing
            dgvticketManagement.DataSource = Ticket.GetAll()
        Catch ex As Exception
            MessageBox.Show("Failed to load Tickets: " & ex.Message, "Error", MessageBoxButtons.OK)
        End Try
    End Sub
    'Private Sub refreshData()
    '    Try
    '        dgvticketManagement.DataSource = Nothing
    '        dgvticketManagement.DataSource = Ticket.GetAll()
    '    Catch ex As Exception
    '        MessageBox.Show("Failed to load Ticket :" & ex.Message, "Error", MessageBoxButtons.OK)
    '    End Try
    'End Sub


    Private Sub Cancel_Click(sender As Object, e As EventArgs) Handles Cancel.Click
        Try
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to Exit Ticket Management??",
            "Confirm Exit Ticket Management",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvTicketManagement_SelectionChanged(sender As Object, e As EventArgs) Handles dgvticketManagement.SelectionChanged
        If dgvticketManagement.SelectedRows.Count > 0 Then
            Dim row = dgvticketManagement.SelectedRows(0)
            ' Map grid columns to your form fields
            BtnNew.Visible = True
            BtnSave.Visible = False
            txtTicketID.Text = row.Cells("TicketID").Value.ToString()
            txtTitle.Text = row.Cells("Title").Value.ToString()
            cmbStatus.Text = row.Cells("Status").Value.ToString()
            cmbPriority.Text = row.Cells("Priority").Value.ToString()
            txtDescription.Text = row.Cells("Description").Value.ToString()

            ' Format CreatedDate as ShortDate
            If row.Cells("CreatedDate").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("CreatedDate").Value) Then
                dtpCreatedDate.Value = Convert.ToDateTime(row.Cells("CreatedDate").Value).ToShortDateString()
            Else
                dtpCreatedDate.Text = String.Empty
            End If
        End If
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Try
            Dim searchText As String = txtSearch.Text.Trim.ToLower()

            Dim allticket = Ticket.GetAll()
            Dim filteredTicket = allticket.Where(Function(r)
                                                     Dim matchesTitle = (r.Title IsNot Nothing AndAlso r.Title.ToLower().Contains(searchText))
                                                     Dim matchesPriority = (r.Priority IsNot Nothing AndAlso r.Priority.ToLower().Contains(searchText))
                                                     Dim matchStatus = (r.Status IsNot Nothing AndAlso r.Status.ToLower().Contains(searchText))
                                                     Dim matchDescription = (r.Description IsNot Nothing AndAlso r.Description.ToLower().Contains(searchText))

                                                     Return matchesTitle OrElse matchesPriority OrElse matchStatus OrElse matchDescription

                                                 End Function).ToList()
            dgvticketManagement.DataSource = Nothing
            dgvticketManagement.DataSource = filteredTicket

        Catch ex As Exception
            MessageBox.Show("Catch error" & ex.Message)
        End Try
    End Sub

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Try
            txtTicketID.Clear()
            txtTitle.Clear()
            txtDescription.Clear()

            cmbStatus.Text = ""
            cmbPriority.Text = ""
            cmbStatus.SelectedIndex = -1
            cmbPriority.SelectedIndex = -1

            dtpCreatedDate.Value = DateTime.Now
            dtpClosedDate.Value = DateTime.Now
            dtpClosedDate.Checked = False
            BtnNew.Visible = False
            BtnSave.Visible = True


        Catch ex As Exception
            MessageBox.Show("Error  clearing form : " & ex.Message)
        End Try
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If String.IsNullOrEmpty(txtTicketID.Text) Then Return
        If MessageBox.Show("Delete this ticket ?", "confirm", MessageBoxButtons.OK) Then
            Try
                Dim ticket As New Ticket With {.TicketID = CInt(txtTicketID.Text)}
                ticket.Delete()
                refreshData()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Restrictions", MessageBoxButtons.OK)

            End Try
        End If
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Try
            Try
                Dim u As New Ticket
                u.Title = txtTitle.Text.Trim()
                u.Status = cmbStatus.Text.Trim()
                u.Priority = cmbPriority.Text.Trim()
                u.Description = txtDescription.Text.Trim()
                u.CreatedBy = txtCreatedBy.Text.Trim()
                u.ClosedDate = dtpClosedDate.Value
                u.CreatedDate = dtpCreatedDate.Value

                If String.IsNullOrEmpty(txtTicketID.Text) Then
                    u.Save()
                    MessageBox.Show("Tickets  Saved Successfully")
                Else
                    u.TicketID = CInt(txtTicketID.Text)
                    u.Update()
                    MessageBox.Show("User updated successfully")
                End If
            Catch ex As Exception
                MessageBox.Show("Error" & ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)

        End Try
    End Sub

    Private Sub dgvticketManagement_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvticketManagement.CellContentClick

    End Sub
End Class