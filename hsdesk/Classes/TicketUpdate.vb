Imports System.Data.SqlClient

Public Class TicketUpdate
    Public Property UpdateID As Integer
    Public Property TicketID As Integer
    Public Property UpdatedBy As Integer
    Public Property UpdateDate As DateTime
    Public Property UpdateText As String

    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@UpdatedBy", UpdatedBy),
            New SqlParameter("@UpdateText", UpdateText)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateTicketUpdate", params)
        Me.UpdateID = Convert.ToInt32(newId)
        Return Me.UpdateID
    End Function

    Public Shared Function Load(ticketId As Integer) As List(Of TicketUpdate)
        Dim updates As New List(Of TicketUpdate)
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@TicketID", ticketId)}
        Using rdr = DbHelper.ExecuteReader("sp_GetTicketUpdates", params)
            While rdr.Read()
                updates.Add(New TicketUpdate With {
                    .UpdateID = rdr("UpdateID"),
                    .TicketID = rdr("TicketID"),
                    .UpdatedBy = rdr("UpdatedBy"),
                    .UpdateDate = rdr("UpdateDate"),
                    .UpdateText = rdr("UpdateText")
                })
            End While
        End Using
        Return updates
    End Function

    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@UpdateID", UpdateID),
            New SqlParameter("@UpdateText", UpdateText)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateTicketUpdate", params)
    End Sub

    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@UpdateID", UpdateID)}
        DbHelper.ExecuteNonQuery("sp_DeleteTicketUpdate", params)
    End Sub

    Public Sub AddTicketUpdate(ticketId As Integer, updatedBy As Integer, updateText As String)
        Dim update As New TicketUpdate With {
        .TicketID = ticketId,
        .UpdatedBy = updatedBy,
        .UpdateText = updateText,
        .UpdateDate = DateTime.Now
    }

        ' Save the new update record to the database
        update.Save()
    End Sub
    Public Shared Function GetAll() As List(Of TicketUpdate)
        Dim ticketupdate As New List(Of TicketUpdate)
        Using rdr = DbHelper.ExecuteReader("sp_GetAllTicketUpdate", Nothing)
            While rdr.Read()
                ticketupdate.Add(New TicketUpdate With {
                    .TicketID = Convert.ToInt32(rdr("TicketID")),
                    .UpdateID = Convert.ToInt32(rdr("UpdateID")),
                    .UpdatedBy = rdr("UpdatedBy").ToString(),
                    .UpdateText = rdr("UpdateText").ToString(),
                    .UpdateDate = Convert.ToDateTime(rdr("UpdateDate"))
                    })
            End While
        End Using
        Return ticketupdate
    End Function
End Class
