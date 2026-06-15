Imports System.Data.SqlClient

Public Class TicketAssignment
    Public Property AssignmentID As Integer
    Public Property TicketID As Integer
    Public Property AssignedTo As Integer
    Public Property AssignedDate As DateTime

    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@AssignedTo", AssignedTo)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateTicketAssignment", params)
        Me.AssignmentID = Convert.ToInt32(newId)
        Return Me.AssignmentID
    End Function

    Public Shared Function Load(ticketId As Integer) As List(Of TicketAssignment)
        Dim assignments As New List(Of TicketAssignment)
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@TicketID", ticketId)}
        Using rdr = DbHelper.ExecuteReader("sp_GetTicketAssignments", params)
            While rdr.Read()
                assignments.Add(New TicketAssignment With {
                    .AssignmentID = rdr("AssignmentID"),
                    .TicketID = rdr("TicketID"),
                    .AssignedTo = rdr("AssignedTo"),
                    .AssignedDate = rdr("AssignedDate")
                })
            End While
        End Using
        Return assignments
    End Function

    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@AssignmentID", AssignmentID),
            New SqlParameter("@AssignedTo", AssignedTo)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateTicketAssignment", params)
    End Sub

    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@AssignmentID", AssignmentID)}
        DbHelper.ExecuteNonQuery("sp_DeleteTicketAssignment", params)
    End Sub
    Public Shared Function GetAll() As List(Of TicketAssignment)
        Dim assignment As New List(Of TicketAssignment)
        Using rdr = DbHelper.ExecuteReader("sp_GetAllAssignment", Nothing)
            While rdr.Read()
                assignment.Add(New TicketAssignment With {
                    .AssignmentID = Convert.ToInt32(rdr("AssignmentID")),
                    .TicketID = Convert.ToInt32(rdr("TicketID")),
                    .AssignedTo = Convert.ToInt32(rdr("AssignedTo")),
                    .AssignedDate = Convert.ToDateTime(rdr("AssignedDate"))
                })
            End While
        End Using
        Return assignment
    End Function

End Class
