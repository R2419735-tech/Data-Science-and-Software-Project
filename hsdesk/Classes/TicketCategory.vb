Imports System.Data.SqlClient

Public Class TicketCategory
    Public Property TicketID As Integer
    Public Property CategoryID As Integer

    ' Create
    Public Function Save() As Boolean
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@CategoryID", CategoryID)
        }
        Dim rows = DbHelper.ExecuteNonQuery("sp_AddTicketCategory", params)
        Return rows > 0
    End Function

    ' Read (Load one link)
    Public Shared Function Load(ticketId As Integer, categoryId As Integer) As TicketCategory
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", ticketId),
            New SqlParameter("@CategoryID", categoryId)
        }
        Using rdr = DbHelper.ExecuteReader("sp_GetTicketCategory", params)
            If rdr.Read() Then
                Return New TicketCategory With {
                    .TicketID = rdr("TicketID"),
                    .CategoryID = rdr("CategoryID")
                }
            End If
        End Using
        Return Nothing
    End Function

    ' Update (not typical for junction tables, but included for consistency)
    Public Sub Update(newCategoryId As Integer)
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@OldCategoryID", CategoryID),
            New SqlParameter("@NewCategoryID", newCategoryId)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateTicketCategory", params)
        Me.CategoryID = newCategoryId
    End Sub

    ' Delete
    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@TicketID", TicketID),
            New SqlParameter("@CategoryID", CategoryID)
        }
        DbHelper.ExecuteNonQuery("sp_DeleteTicketCategory", params)
    End Sub
    Public Shared Function GetAll() As List(Of Category)
        Dim category As New List(Of Category)
        Using rdr = DbHelper.ExecuteReader("sp_GetAllCategor", Nothing)
            While rdr.Read()
                category.Add(New Category With {
                             .CategoryID = Convert.ToInt32(rdr("CategoryID")),
                             .Name = rdr("Name").ToString(),
                             .Description = rdr("Descripition").ToString()
                             })
            End While
        End Using
        Return category
    End Function
End Class