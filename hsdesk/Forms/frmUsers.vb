Public Class frmUsers
    Private Sub frmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadRoles() ' Load ComboBox first
        RefreshUserGrid()
    End Sub
    Private Sub LoadRoles()
        Try
            cmbRole.DataSource = UserRole.GetAll()
            cmbRole.DisplayMember = "RoleName"
            cmbRole.ValueMember = "RoleName" ' Your class uses String Role
        Catch ex As Exception
            MessageBox.Show("Error loading roles: " & ex.Message)
        End Try
    End Sub
    Private Sub RefreshUserGrid()
        ' Note: You'll need a "GetAll" method in your User class or a direct SQL call
        Try
            dgvUsers.DataSource = Nothing
            dgvUsers.DataSource = User.GetAll()
        Catch ex As Exception
            MessageBox.Show("Failed to load Users: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' 3. Save User (Create or Update)
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Try
                Dim u As New User()
                u.Username = txtUsername.Text.Trim()
                u.Email = txtEmail.Text.Trim()
                u.Role = cmbRole.SelectedValue.ToString()

                If String.IsNullOrEmpty(txtUserID.Text) Then
                    u.Save(txtPassword.Text)
                    MessageBox.Show("User created successfully!")
                Else
                    ' UPDATE
                    u.UserID = CInt(txtUserID.Text)
                    u.Update()
                    MessageBox.Show("User updated successfully!")
                End If

                RefreshUserGrid()
                ClearFields()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub ClearFields()
        txtUserID.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        txtEmail.Clear()
        txtUsername.Enabled = True
        txtPassword.Enabled = True
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
        btnNew.Visible = False
        btnSave.Visible = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrEmpty(txtUserID.Text) Then Return

        If MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Dim u As New User With {.UserID = CInt(txtUserID.Text)}
                u.Delete()
                RefreshUserGrid()
                ClearFields()
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Try
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to Exit User Management??",
            "Confirm Exit User Management",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvUsers.Rows(e.RowIndex)
            txtUserID.Text = row.Cells("UserID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtEmail.Text = row.Cells("Email").Value.ToString()
            cmbRole.SelectedValue = row.Cells("Role").Value.ToString()

            ' Disable username/password editing for updates if desired
            txtUsername.Enabled = False
            txtPassword.Enabled = False
        End If
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If dgvUsers.SelectedRows.Count > 0 Then
            Dim row = dgvUsers.SelectedRows(0)
            txtUserID.Text = row.Cells("UserID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtPassword.Text = row.Cells("PasswordHash").Value.ToString()
            txtEmail.Text = row.Cells("Email").Value.ToString()
            cmbRole.Text = row.Cells("Role").Value.ToString()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim searchText As String = txtSearch.Text.Trim().ToLower()

            ' 1. Get the full list from the database
            Dim allUsers = User.GetAll()

            ' 2. Corrected Multi-line Lambda for filtering
            Dim filteredUsers = allUsers.Where(Function(r)
                                                   Dim matchesName = r.Username.ToLower().Contains(searchText)
                                                   Dim matchesEmail = (r.Email IsNot Nothing AndAlso r.Email.ToLower().Contains(searchText))
                                                   Return matchesName OrElse matchesEmail
                                               End Function).ToList()

            ' 3. Re-bind the grid
            dgvUsers.DataSource = Nothing
            dgvUsers.DataSource = filteredUsers

        Catch ex As Exception
            MessageBox.Show("Search Error: " & ex.Message)
        End Try
    End Sub
End Class