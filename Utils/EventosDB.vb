Imports System.Data.SqlClient
Imports System.Data

Public Class EventosDB

    ' INSERTAR
    Public Shared Sub Insertar(e As Eventos)
        Using conn As SqlConnection = DBHelper.GetConnection()
            Dim query As String = "INSERT INTO Eventos 
            (NombreEvento, FechaInicio, FechaFin, Deporte, Cancha, Participantes, Capitan,
             MaxParticipantes, Categoria, Costo, MetodoPago, EstadoPago, Ubicacion,
             Servicios, Duracion, Materiales, Premios, Snacks, Reglamento, Notas)
            VALUES (@NombreEvento, @FechaInicio, @FechaFin, @Deporte, @Cancha, @Participantes,
             @Capitan, @MaxParticipantes, @Categoria, @Costo, @MetodoPago, @EstadoPago,
             @Ubicacion, @Servicios, @Duracion, @Materiales, @Premios, @Snacks,
             @Reglamento, @Notas)"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@NombreEvento", e.NombreEvento)
            cmd.Parameters.AddWithValue("@FechaInicio", e.FechaInicio)
            cmd.Parameters.AddWithValue("@FechaFin", e.FechaFin)
            cmd.Parameters.AddWithValue("@Deporte", e.Deporte)
            cmd.Parameters.AddWithValue("@Cancha", e.Cancha)
            cmd.Parameters.AddWithValue("@Participantes", e.Participantes)
            cmd.Parameters.AddWithValue("@Capitan", e.Capitan)
            cmd.Parameters.AddWithValue("@MaxParticipantes", e.MaxParticipantes)
            cmd.Parameters.AddWithValue("@Categoria", e.Categoria)
            cmd.Parameters.AddWithValue("@Costo", e.Costo)
            cmd.Parameters.AddWithValue("@MetodoPago", e.MetodoPago)
            cmd.Parameters.AddWithValue("@EstadoPago", e.EstadoPago)
            cmd.Parameters.AddWithValue("@Ubicacion", e.Ubicacion)
            cmd.Parameters.AddWithValue("@Servicios", e.Servicios)
            cmd.Parameters.AddWithValue("@Duracion", e.Duracion)
            cmd.Parameters.AddWithValue("@Materiales", e.Materiales)
            cmd.Parameters.AddWithValue("@Premios", e.Premios)
            cmd.Parameters.AddWithValue("@Snacks", e.Snacks)
            cmd.Parameters.AddWithValue("@Reglamento", e.Reglamento)
            cmd.Parameters.AddWithValue("@Notas", e.Notas)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' LISTAR
    Public Shared Function ObtenerEventos() As DataTable
        Dim dt As New DataTable()
        Using conn As SqlConnection = DBHelper.GetConnection()
            Dim cmd As New SqlCommand("SELECT * FROM Eventos", conn)
            conn.Open()
            dt.Load(cmd.ExecuteReader())
        End Using
        Return dt
    End Function

    ' ELIMINAR
    Public Shared Sub Eliminar(id As Integer)
        Using conn As SqlConnection = DBHelper.GetConnection()
            Dim cmd As New SqlCommand("DELETE FROM Eventos WHERE IdEvento=@Id", conn)
            cmd.Parameters.AddWithValue("@Id", id)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' ACTUALIZAR
    Public Shared Sub Actualizar(e As Eventos)
        Using conn As SqlConnection = DBHelper.GetConnection()
            Dim query As String = "UPDATE Eventos SET 
                NombreEvento=@NombreEvento,
                FechaInicio=@FechaInicio,
                FechaFin=@FechaFin,
                Deporte=@Deporte,
                Cancha=@Cancha,
                Participantes=@Participantes,
                Capitan=@Capitan,
                MaxParticipantes=@MaxParticipantes,
                Categoria=@Categoria,
                Costo=@Costo,
                MetodoPago=@MetodoPago,
                EstadoPago=@EstadoPago,
                Ubicacion=@Ubicacion,
                Servicios=@Servicios,
                Duracion=@Duracion,
                Materiales=@Materiales,
                Premios=@Premios,
                Snacks=@Snacks,
                Reglamento=@Reglamento,
                Notas=@Notas
                WHERE IdEvento=@IdEvento"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@IdEvento", e.IdEvento)
            cmd.Parameters.AddWithValue("@NombreEvento", e.NombreEvento)
            cmd.Parameters.AddWithValue("@FechaInicio", e.FechaInicio)
            cmd.Parameters.AddWithValue("@FechaFin", e.FechaFin)
            cmd.Parameters.AddWithValue("@Deporte", e.Deporte)
            cmd.Parameters.AddWithValue("@Cancha", e.Cancha)
            cmd.Parameters.AddWithValue("@Participantes", e.Participantes)
            cmd.Parameters.AddWithValue("@Capitan", e.Capitan)
            cmd.Parameters.AddWithValue("@MaxParticipantes", e.MaxParticipantes)
            cmd.Parameters.AddWithValue("@Categoria", e.Categoria)
            cmd.Parameters.AddWithValue("@Costo", e.Costo)
            cmd.Parameters.AddWithValue("@MetodoPago", e.MetodoPago)
            cmd.Parameters.AddWithValue("@EstadoPago", e.EstadoPago)
            cmd.Parameters.AddWithValue("@Ubicacion", e.Ubicacion)
            cmd.Parameters.AddWithValue("@Servicios", e.Servicios)
            cmd.Parameters.AddWithValue("@Duracion", e.Duracion)
            cmd.Parameters.AddWithValue("@Materiales", e.Materiales)
            cmd.Parameters.AddWithValue("@Premios", e.Premios)
            cmd.Parameters.AddWithValue("@Snacks", e.Snacks)
            cmd.Parameters.AddWithValue("@Reglamento", e.Reglamento)
            cmd.Parameters.AddWithValue("@Notas", e.Notas)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

End Class