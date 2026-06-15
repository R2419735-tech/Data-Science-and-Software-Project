Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username = txtUsername.Text.Trim()
        Dim password = txtPassword.Text.Trim()

        Dim loggedInUser As User = User.Login(username, password)
        'GUserName = txtUsername.Text.Trim()
        If loggedInUser IsNot Nothing Then
            'MessageBox.Show("Welcome " & loggedInUser.Username)
            Dim mainForm As New frmMainForm()
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Private Function ComputeSha256Hash(rawData As String) As String
        Using sha256 = Security.Cryptography.SHA256.Create()
            Dim bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(rawData))
            Return BitConverter.ToString(bytes).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Try
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to cancel and close this window?",
            "Confirm Cancel",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class