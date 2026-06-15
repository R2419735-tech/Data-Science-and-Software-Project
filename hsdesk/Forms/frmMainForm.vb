Public Class frmMainForm
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Try
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to Exit the System?",
            "Confirm Exit System",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub LoadFormIntoPanel(ByVal childForm As Form)
        Try
            ' 1. Clear the panel of any existing forms/controls
            MainPanel.Controls.Clear()

            ' 2. Set the form properties so it behaves like a control
            childForm.TopLevel = False
            childForm.FormBorderStyle = FormBorderStyle.None
            childForm.Dock = DockStyle.Fill

            ' 3. Add it to the panel and show it
            MainPanel.Controls.Add(childForm)
            childForm.Show()

        Catch ex As Exception
            Throw New Exception("Panel Load Error: " & ex.Message)
        End Try
    End Sub
    Private Sub LinkLabelUserRoles_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelUserRoles.LinkClicked
        Try
            ' 1. Create the instance of the form
            Dim frm As New frmUserRoles()

            ' 2. Call the helper method to load it into the panel
            LoadFormIntoPanel(frm)

        Catch ex As Exception
            MessageBox.Show("Error loading roles screen: " & ex.Message)
        End Try
    End Sub

    Private Sub LinkLabelUsers_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelUsers.LinkClicked
        Try
            ' 1. Create the instance of the form
            Dim frm As New frmUsers

            ' 2. Call the helper method to load it into the panel
            LoadFormIntoPanel(frm)

        Catch ex As Exception
            MessageBox.Show("Error loading roles screen: " & ex.Message)
        End Try
    End Sub

    Private Sub frmMainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LinkLabelTickets_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelTickets.LinkClicked
        Try
            ' 1. Create the instance of the form
            Dim frm As New frmTickets()

            ' 2. Call the helper method to load it into the panel
            LoadFormIntoPanel(frm)

        Catch ex As Exception
            MessageBox.Show("Error loading  tickets " & ex.Message)
        End Try
    End Sub

    Private Sub LinkLabelAttachments_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelAttachments.LinkClicked
        Try
            Dim frm As New frmAttachment()
            LoadFormIntoPanel(frm)
        Catch ex As Exception
            MessageBox.Show("Error  loading attachments" & ex.Message)

        End Try
    End Sub

    Private Sub LinkLabelCAtegories_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelCAtegories.LinkClicked
        Try
            Dim frm As New Categoryvb()
            LoadFormIntoPanel(frm)
        Catch ex As Exception
            MessageBox.Show("Error loading Categories" & ex.Message)
        End Try
    End Sub

    Private Sub LinkLabelUpdates_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelUpdates.LinkClicked
        Try
            Dim frm As New frmTicketUpdate()
            LoadFormIntoPanel(frm)
        Catch ex As Exception
            MessageBox.Show("Error loading ticket updates" & ex.Message)

        End Try
    End Sub

    Private Sub LinkLabelAssignments_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelAssignments.LinkClicked
        Try
            Dim frm As New frmAssignment()
            LoadFormIntoPanel(frm)
        Catch ex As Exception
            MessageBox.Show("Error loading  Ticket Assignment " & ex.Message)

        End Try
    End Sub
End Class