Imports System.Data.SqlClient

Public Class AuditLog
    Public Property AuditID As Integer
    Public Property TableName As String
    Public Property Action As String
    Public Property RecordID As Integer
    Public Property UserName As String
    Public Property ActionDate As DateTime
    Public Property Details As String

    ' Create
    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TableName", TableName),
            New SqlParameter("@Action", Action),
            New SqlParameter("@RecordID", RecordID),
            New SqlParameter("@UserName", UserName),
            New SqlParameter("@Details", Details)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateAuditLog", params)
        Me.AuditID = Convert.ToInt32(newId)
        Return Me.AuditID
    End Function

    ' Read
    Public Shared Function Load(auditId As Integer) As AuditLog
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AuditID", auditId)
        }
        Using rdr = DbHelper.ExecuteReader("sp_GetAuditLog", params)
            If rdr.Read() Then
                Return New AuditLog With {
                    .AuditID = rdr("AuditID"),
                    .TableName = rdr("TableName"),
                    .Action = rdr("Action"),
                    .RecordID = rdr("RecordID"),
                    .UserName = rdr("UserName"),
                    .ActionDate = rdr("ActionDate"),
                    .Details = rdr("Details")
                }
            End If
        End Using
        Return Nothing
    End Function

    ' Update
    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AuditID", AuditID),
            New SqlParameter("@TableName", TableName),
            New SqlParameter("@Action", Action),
            New SqlParameter("@RecordID", RecordID),
            New SqlParameter("@UserName", UserName),
            New SqlParameter("@ActionDate", ActionDate),
            New SqlParameter("@Details", Details)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateAuditLog", params)
    End Sub

    ' Delete
    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AuditID", AuditID)
        }
        DbHelper.ExecuteNonQuery("sp_DeleteAuditLog", params)
    End Sub
End Class
