Public Class frmUserRoles

    Private Sub frmUserRoles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid()
        refreshData()
        BtnSave.Visible = False
    End Sub
    Private Sub ConfigureGrid()
        dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRoles.MultiSelect = False
        dgvRoles.ReadOnly = True
        dgvRoles.AllowUserToAddRows = False
        dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    Private Sub refreshData()
        Try
            dgvRoles.DataSource = Nothing
            dgvRoles.DataSource = UserRole.GetAll()
        Catch ex As Exception
            MessageBox.Show("Failed to load roles :" & ex.Message, "Error", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub ClearInputs()
        txtRoleID.Clear()
        txtRoleName.Clear()
        txtDescription.Clear()
        dgvRoles.ClearSelection()
        txtRoleName.Focus()
    End Sub

    Private Sub dgvRoles_SelectionChanged(sender As Object, e As EventArgs) Handles dgvRoles.SelectionChanged
        If dgvRoles.SelectedRows.Count > 0 Then
            Dim rows = dgvRoles.SelectedRows(0)
            txtRoleID.Text = rows.Cells("RoleID").Value.ToString()
            txtRoleName.Text = rows.Cells("RoleName").Value.ToString.ToString()
            txtDescription.Text = rows.Cells("Description").Value.ToString()
        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        If String.IsNullOrWhiteSpace(txtRoleName.Text) Then
            MessageBox.Show("Role Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim role As New UserRole()
            role.RoleName = txtRoleName.Text.Trim()
            role.Description = txtDescription.Text.Trim()

            If String.IsNullOrEmpty(txtRoleID.Text) Then
                role.Save() ' New Record
                MessageBox.Show("Role saved successfully!")
            Else
                role.RoleID = CInt(txtRoleID.Text)
                role.Update() ' Update existing
                MessageBox.Show("Role updated successfully!")
            End If

            refreshData()
            ClearInputs()
            BtnNew.Visible = True
            BtnSave.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If String.IsNullOrEmpty(txtRoleID.Text) Then Return

        If MessageBox.Show("Delete this role?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Dim role As New UserRole With {.RoleID = CInt(txtRoleID.Text)}
                role.Delete()
                refreshData()
                ClearInputs()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Restriction", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        ClearInputs()
        BtnNew.Visible = False
        BtnSave.Visible = True
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Try
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to Exit Role Management??",
            "Confirm Exit User Roles",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Try
            Dim searchText As String = txtSearch.Text.Trim().ToLower()

            ' 1. Get the full list from the database
            Dim allRoles = UserRole.GetAll()

            ' 2. Corrected Multi-line Lambda for filtering
            Dim filteredRoles = allRoles.Where(Function(r)
                                                   Dim matchesName = r.RoleName.ToLower().Contains(searchText)
                                                   Dim matchesDesc = (r.Description IsNot Nothing AndAlso r.Description.ToLower().Contains(searchText))
                                                   Return matchesName OrElse matchesDesc
                                               End Function).ToList()

            ' 3. Re-bind the grid
            dgvRoles.DataSource = Nothing
            dgvRoles.DataSource = filteredRoles

        Catch ex As Exception
            MessageBox.Show("Search Error: " & ex.Message)
        End Try
    End Sub


End Class