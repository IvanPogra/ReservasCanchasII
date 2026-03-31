Imports System.Data.SqlClient
Imports System.Configuration

Public Class DBHelper

    ' Opción recomendada: usar Web.config
    Public Shared Function GetConnection() As SqlConnection
        Try
            Dim connString As String = ConfigurationManager.ConnectionStrings("CanchasDBConnectionString").ConnectionString
            Return New SqlConnection(connString)
        Catch ex As Exception
            Throw New Exception("Error al obtener la conexión: " & ex.Message)
        End Try
    End Function

End Class