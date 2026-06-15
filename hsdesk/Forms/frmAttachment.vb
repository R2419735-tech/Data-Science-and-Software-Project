Imports System.Data.SqlClient
Public Class frmAttachment
    Private Sub frmAttachment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGrid()
        RefreshData()
        btnSave.Visible = False
    End Sub
    Private Sub ConfigureGrid()
        dgvAttachment.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAttachment.MultiSelect = False
        dgvAttachment.ReadOnly = True
        dgvAttachment.AllowUserToAddRows = False
        dgvAttachment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.Fill
    End Sub
    Private Sub RefreshData()
        Try
            dgvAttachment.DataSource = Nothing
            dgvAttachment.DataSource = Attachment.getAll()
        Catch ex As Exception
            MessageBox.Show("Failed to load roles: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to cancel this Attachment", "Confirm exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An error occured : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit Attachment Management?", "Confirm exit Attachment", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("An Error occured: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Try
                Dim u As New Attachment
                u.TicketID = txtTicketID.Text.Trim()
                u.FilePath = txtFilePath.Text.Trim()
                u.UploadedBy = txtUploadedBy.Text.Trim()
                u.UploadDate = dtpUploadedDate.Value
                If String.IsNullOrEmpty(txtAttachmentID.Text) Then
                    u.Save()
                    MessageBox.Show("Tickets Saved Successfully")
                Else
                    u.AttachmentID = CInt(txtAttachmentID.Text)
                    u.Update()
                    MessageBox.Show("Tickets Updated Successfully")
                End If
            Catch ex As Exception
                MessageBox.Show("Error" & ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub


    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            txtAttachmentID.Clear()
            txtFilePath.Clear()
            txtUploadedBy.Clear()
            txtTicketID.Clear()

            dtpUploadedDate.Value = DateTime.Now
            btnNew.Visible = False
            btnSave.Visible = True
        Catch ex As Exception
            MessageBox.Show("Error Clearing form" & ex.Message)
        End Try

    End Sub

    Private Sub dgvAttachment_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAttachment.SelectionChanged
        If dgvAttachment.SelectedRows.Count > 0 Then
            Dim rows = dgvAttachment.SelectedRows(0)
            btnNew.Visible = True
            btnSave.Visible = False
            txtTicketID.Text = rows.Cells("TicketID").Value.ToString()
            txtAttachmentID.Text = rows.Cells("AttachmentID").Value.ToString()
            txtFilePath.Text = rows.Cells("FilePath").Value.ToString()
            txtUploadedBy.Text = rows.Cells("UploadedBy").Value.ToString()
            If rows.Cells("UploadDate").Value IsNot Nothing AndAlso Not IsDBNull(rows.Cells("UploadDate").Value) Then
                dtpUploadedDate.Value = Convert.ToDateTime(rows.Cells("UploadDate").Value).ToShortDateString()
            Else
                dtpUploadedDate.Text = String.Empty
            End If



        End If
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If Not String.IsNullOrEmpty(txtAttachmentID.Text) Then
            If MessageBox.Show("Do you want to delete this attachment", "confirm", MessageBoxButtons.OK) Then
                Try
                    Dim attachment As New Attachment With {.AttachmentID = CInt(txtAttachmentID.Text)}
                    attachment.Delete()
                    RefreshData()
                    MessageBox.Show("Attachment Deleted successfully ")
                Catch ex As Exception
                    MessageBox.Show("Error" & ex.Message)
                End Try
            End If
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Try

            Catch ex As Exception

            End Try
        Catch ex As Exception

        End Try
    End Sub
End Class