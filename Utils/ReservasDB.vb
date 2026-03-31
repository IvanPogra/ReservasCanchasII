Imports System.Data.SqlClient
Imports System.Data

Public Class ReservasDB

    ' CONSULTAR TODOS
    Public Shared Function ObtenerTodos() As DataTable
        Dim dt As New DataTable
        Try
            Using conn = DBHelper.GetConnection()
                conn.Open()
                Dim da As New SqlDataAdapter("SELECT * FROM Reservas", conn)
                da.Fill(dt)
            End Using
        Catch ex As Exception
            Throw New Exception("Error al consultar: " & ex.Message)
        End Try
        Return dt
    End Function

    ' VALIDAR SOLAPE
    Public Shared Function ExisteSolape(fecha As Date, hi As TimeSpan, hf As TimeSpan) As Boolean
        Try
            Using conn = DBHelper.GetConnection()
                conn.Open()
                Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Reservas WHERE Fecha=@f AND (@hi < HoraFin AND @hf > HoraInicio)", conn)
                cmd.Parameters.AddWithValue("@f", fecha)
                cmd.Parameters.AddWithValue("@hi", hi)
                cmd.Parameters.AddWithValue("@hf", hf)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        Catch ex As Exception
            Throw New Exception("Error validando solape: " & ex.Message)
        End Try
    End Function

    ' INSERTAR
    Public Shared Sub Insertar(r As Reserva)
        Try
            If ExisteSolape(r.Fecha, r.HoraInicio, r.HoraFin) Then
                Throw New Exception("Ya existe una reserva en ese horario.")
            End If

            Using conn = DBHelper.GetConnection()
                conn.Open()
                Dim cmd As New SqlCommand("INSERT INTO Reservas VALUES(@n,@a1,@a2,@t,@e,@f,@hi,@hf,@d,@tj,@tc,@td,@mc,@mp,@tp)", conn)

                cmd.Parameters.AddWithValue("@n", r.Nombre)
                cmd.Parameters.AddWithValue("@a1", r.Apellido1)
                cmd.Parameters.AddWithValue("@a2", r.Apellido2)
                cmd.Parameters.AddWithValue("@t", r.Telefono)
                cmd.Parameters.AddWithValue("@e", r.Email)
                cmd.Parameters.AddWithValue("@f", r.Fecha)
                cmd.Parameters.AddWithValue("@hi", r.HoraInicio)
                cmd.Parameters.AddWithValue("@hf", r.HoraFin)
                cmd.Parameters.AddWithValue("@d", r.Duracion)
                cmd.Parameters.AddWithValue("@tj", r.TipoJuego)
                cmd.Parameters.AddWithValue("@tc", r.TipoCancha)
                cmd.Parameters.AddWithValue("@td", r.TipoDia)
                cmd.Parameters.AddWithValue("@mc", r.MontoCancha)
                cmd.Parameters.AddWithValue("@mp", r.MontoPago)
                cmd.Parameters.AddWithValue("@tp", r.TipoPago)

                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            Throw New Exception("Error al guardar: " & ex.Message)
        End Try
    End Sub

    ' ELIMINAR
    Public Shared Sub Eliminar(id As Integer)
        Try
            Using conn = DBHelper.GetConnection()
                conn.Open()
                Dim cmd As New SqlCommand("DELETE FROM Reservas WHERE Id=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Throw New Exception("Error al eliminar: " & ex.Message)
        End Try
    End Sub

    ' ACTUALIZAR
    Public Shared Sub Actualizar(r As Reserva)
        Try
            Using conn = DBHelper.GetConnection()
                conn.Open()
                Dim cmd As New SqlCommand("
                UPDATE Reservas SET 
                Nombre=@n, Apellido1=@a1, Apellido2=@a2,
                Telefono=@t, Email=@e,
                TipoJuego=@tj, TipoPago=@tp
                WHERE Id=@id", conn)

                cmd.Parameters.AddWithValue("@n", r.Nombre)
                cmd.Parameters.AddWithValue("@a1", r.Apellido1)
                cmd.Parameters.AddWithValue("@a2", r.Apellido2)
                cmd.Parameters.AddWithValue("@t", r.Telefono)
                cmd.Parameters.AddWithValue("@e", r.Email)
                cmd.Parameters.AddWithValue("@tj", r.TipoJuego)
                cmd.Parameters.AddWithValue("@tp", r.TipoPago)
                cmd.Parameters.AddWithValue("@id", r.Id)

                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            Throw New Exception("Error al actualizar: " & ex.Message)
        End Try
    End Sub

End Class
