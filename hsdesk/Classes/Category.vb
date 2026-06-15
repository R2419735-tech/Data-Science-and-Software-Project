Imports System.Data.SqlClient

Public Class Category
    Public Property CategoryID As Integer
    Public Property Name As String
    Public Property Description As String

    Public Function Save() As Integer
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Name", Name),
            New SqlParameter("@Description", Description)
        }
        Dim newId = DbHelper.ExecuteScalar("sp_CreateCategory", params)
        Me.CategoryID = Convert.ToInt32(newId)
        Return Me.CategoryID
    End Function

    Public Shared Function Load(categoryId As Integer) As Category
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@CategoryID", categoryId)}
        Using rdr = DbHelper.ExecuteReader("sp_GetCategory", params)
            If rdr.Read() Then
                Return New Category With {
                    .CategoryID = rdr("CategoryID"),
                    .Name = rdr("Name"),
                    .Description = rdr("Description")
                }
            End If
        End Using
        Return Nothing
    End Function

    Public Sub Update()
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@CategoryID", CategoryID),
            New SqlParameter("@Name", Name),
            New SqlParameter("@Description", Description)
        }
        DbHelper.ExecuteNonQuery("sp_UpdateCategory", params)
    End Sub

    Public Sub Delete()
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@CategoryID", CategoryID)}
        DbHelper.ExecuteNonQuery("sp_DeleteCategory", params)
    End Sub
End Class
