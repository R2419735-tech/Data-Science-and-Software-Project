Imports System.Data.SqlClient

Public Class Ticket
    Public Property TicketID As Integer
    Public Property Title As String
    Public Property Description As String
    Public Property Status As String
    Public Property Priority As String
    Public Property CreatedDate As DateTime
    Public Property ClosedDate As Nullable(Of DateTime)
    Public Property CreatedBy As Integer

    ' Create
    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Title", Title),
            New SqlParameter("@Description", Description),
            New SqlParameter("@Status", Status),
            New SqlParameter("@Priority", Priority),
            New SqlParameter("@CreatedBy", CreatedBy)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateTicket", params)
        Me.TicketID = Convert.ToInt32(newId)
        Return Me.TicketID
    End Function
    Public Shared Function GetAll() As List(Of Ticket)
        Dim tickets As New List(Of Ticket)

        Using rdr = DbHelper.ExecuteReader("sp_GetAllTickets", Nothing)
            While rdr.Read()
                tickets.Add(New Ticket With {
                    .TicketID = Convert.ToInt32(rdr("TicketID")),
                    .Title = rdr("Title").ToString(),
                    .Description = rdr("Description").ToString(),
                    .Status = rdr("Status").ToString(),
                    .Priority = rdr("Priority").ToString(),
                    .CreatedDate = Convert.ToDateTime(rdr("Created"))
                })
            End While
        End Using
        Return tickets
    End Function
    ' Read
    Public Shared Function Load(ticketId As Integer) As Ticket
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", ticketId)
        }
        Using rdr = DbHelper.ExecuteReader("sp_GetTicket", params)
            If rdr.Read() Then
                Return New Ticket With {
                    .TicketID = rdr("TicketID"),
                    .Title = rdr("Title"),
                    .Description = rdr("Description"),
                    .Status = rdr("Status"),
                    .Priority = rdr("Priority"),
                    .CreatedDate = rdr("CreatedDate"),
                    .ClosedDate = If(IsDBNull(rdr("ClosedDate")), Nothing, rdr("ClosedDate")),
                    .CreatedBy = rdr("CreatedBy")
                }
            End If
        End Using
        Return Nothing
    End Function

    ' Update
    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@Status", Status),
            New SqlParameter("@Priority", Priority),
            New SqlParameter("@ClosedDate", If(ClosedDate.HasValue, ClosedDate.Value, DBNull.Value))
        }
        DbHelper.ExecuteNonQuery("sp_UpdateTicket", params)
    End Sub

    ' Delete
    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID)
        }
        DbHelper.ExecuteNonQuery("sp_DeleteTicket", params)
    End Sub
End Class
