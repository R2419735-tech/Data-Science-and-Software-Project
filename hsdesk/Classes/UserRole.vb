Imports System.Data.SqlClient

Public Class UserRole
    Public Property RoleID As Integer
    Public Property RoleName As String
    Public Property Description As String

    Public Function Save() As Integer
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@RoleName", RoleName),
                New SqlParameter("@Description", If(String.IsNullOrEmpty(Description), DBNull.Value, Description))
            }

            Dim newId = DbHelper.ExecuteScalar("sp_AddUserRoles", params)
            Me.RoleID = Convert.ToInt32(newId)
            Return Me.RoleID
        Catch ex As Exception
            Throw New Exception("Could not save Role: " & ex.Message)
        End Try
    End Function


    Public Shared Function Load(roleId As Integer) As UserRole
        Dim params As New List(Of SqlParameter) From {New SqlParameter("@RoleID", roleId)}

        Using rdr = DbHelper.ExecuteReader("sp_GetByIDUserRoles", params)
            If rdr.Read() Then
                Return New UserRole With {
                    .RoleID = Convert.ToInt32(rdr("RoleID")),
                    .RoleName = rdr("RoleName").ToString(),
                    .Description = rdr("Description").ToString()
                }
            End If
        End Using
        Return Nothing
    End Function

    Public Shared Function GetAll() As List(Of UserRole)
        Dim roles As New List(Of UserRole)

        Using rdr = DbHelper.ExecuteReader("sp_GetAllUserRoles", Nothing)
            While rdr.Read()
                roles.Add(New UserRole With {
                    .RoleID = Convert.ToInt32(rdr("RoleID")),
                    .RoleName = rdr("RoleName").ToString(),
                    .Description = rdr("Description").ToString()
                })
            End While
        End Using
        Return roles
    End Function

    Public Sub Update()
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@RoleID", RoleID),
                New SqlParameter("@RoleName", RoleName),
                New SqlParameter("@Description", If(String.IsNullOrEmpty(Description), DBNull.Value, Description))
            }
            DbHelper.ExecuteNonQuery("sp_UpdateUserRoles", params)
        Catch ex As Exception
            Throw New Exception("Could not update Role: " & ex.Message)
        End Try
    End Sub

    Public Sub Delete()
        Try
            Dim params As New List(Of SqlParameter) From {New SqlParameter("@RoleID", RoleID)}
            DbHelper.ExecuteNonQuery("sp_DeleteUserRoles", params)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Overrides Function ToString() As String
        Return Me.RoleName
    End Function
End Class