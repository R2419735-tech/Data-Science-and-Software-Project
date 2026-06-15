Imports System.Data.SqlClient

Public Class Attachment
    Public Property AttachmentID As Integer
    Public Property TicketID As Integer
    Public Property FilePath As String
    Public Property UploadedBy As Integer
    Public Property UploadDate As DateTime

    ' Create
    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@FilePath", FilePath),
            New SqlParameter("@UploadedBy", UploadedBy)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateAttachment", params)
        Me.AttachmentID = Convert.ToInt32(newId)
        Return Me.AttachmentID
    End Function

    ' Read
    Public Shared Function Load(attachmentId As Integer) As Attachment
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AttachmentID", attachmentId)
        }
        Using rdr = DbHelper.ExecuteReader("sp_GetAttachment", params)
            If rdr.Read() Then
                Return New Attachment With {
                    .AttachmentID = rdr("AttachmentID"),
                    .TicketID = rdr("TicketID"),
                    .FilePath = rdr("FilePath"),
                    .UploadedBy = rdr("UploadedBy"),
                    .UploadDate = rdr("UploadDate")
                }
            End If
        End Using
        Return Nothing
    End Function

    ' Update
    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AttachmentID", AttachmentID),
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@FilePath", FilePath),
            New SqlParameter("@UploadedBy", UploadedBy),
            New SqlParameter("@UploadDate", UploadDate)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateAttachment", params)
    End Sub

    ' Delete
    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AttachmentID", AttachmentID)
        }
        DbHelper.ExecuteNonQuery("sp_DeleteAttachment", params)
    End Sub
    Public Shared Function getAll() As List(Of Attachment)
        Dim attachment As New List(Of Attachment)
        Using rdr = DbHelper.ExecuteReader("sp_GetAllAttachment", Nothing)
            While rdr.Read()
                attachment.Add(New Attachment With {
                               .AttachmentID = Convert.ToInt32(rdr("AttachmentID")),
                               .TicketID = Convert.ToInt32(rdr("TicketID")),
                               .FilePath = rdr("FilePath").ToString(),
                               .UploadedBy = rdr("UploadedBy").ToString(),
                               .UploadDate = Convert.ToDateTime(rdr("UploadDate"))
                               })
            End While
        End Using
        Return attachment
    End Function
End Class
