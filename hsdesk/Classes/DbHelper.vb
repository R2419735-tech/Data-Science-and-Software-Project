Imports System.Data.SqlClient

Public Class DbHelper
    Private Shared connectionString As String = "Data Source=(local);Initial Catalog=hdesk;Integrated Security=True"

    Public Shared Function ExecuteNonQuery(spName As String, params As List(Of SqlParameter)) As Integer
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(spName, conn)
                cmd.CommandType = CommandType.StoredProcedure
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteScalar(spName As String, params As List(Of SqlParameter)) As Object
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(spName, conn)
                cmd.CommandType = CommandType.StoredProcedure
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteReader(spName As String, params As List(Of SqlParameter)) As SqlDataReader
        Dim conn As New SqlConnection(connectionString)
        Dim cmd As New SqlCommand(spName, conn)
        cmd.CommandType = CommandType.StoredProcedure
        If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
        conn.Open()
        Return cmd.ExecuteReader(CommandBehavior.CloseConnection)
    End Function
End Class
