Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class Eventos
    Inherits System.Web.UI.Page

    Dim cn As New SqlConnection(ConfigurationManager.ConnectionStrings("CanchasDBConnectionString").ConnectionString)

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Cargar()
        End If
    End Sub

    Sub Cargar()
        Dim da As New SqlDataAdapter("SELECT * FROM Eventos", cn)
        Dim dt As New DataTable()
        da.Fill(dt)

        gvEventos.DataSource = dt
        gvEventos.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        '  Validación básica
        If txtNombreEvento.Text = "" Or txtFechaInicio.Text = "" Or txtFechaFin.Text = "" Then
            Exit Sub
        End If

        '  Conversiones correctas
        Dim fechaInicio As DateTime = DateTime.Parse(txtFechaInicio.Text)
        Dim fechaFin As DateTime = DateTime.Parse(txtFechaFin.Text)
        Dim participantes As Integer = 0
        Dim duracion As Integer = 0
        Dim costo As Decimal = 0

        Integer.TryParse(txtParticipantes.Text, participantes)
        Integer.TryParse(txtDuracion.Text, duracion)
        Decimal.TryParse(txtCosto.Text, costo)

        Dim cmd As New SqlCommand("INSERT INTO Eventos 
        (NombreEvento, FechaInicio, FechaFin, Deporte, Cancha, Participantes, Categoria, Costo, MetodoPago, EstadoPago, Ubicacion, Servicios, Duracion, Materiales, Premios, Notas)
        VALUES
        (@NombreEvento, @FechaInicio, @FechaFin, @Deporte, @Cancha, @Participantes, @Categoria, @Costo, @MetodoPago, @EstadoPago, @Ubicacion, @Servicios, @Duracion, @Materiales, @Premios, @Notas)", cn)

        ' Parámetros
        cmd.Parameters.AddWithValue("@NombreEvento", txtNombreEvento.Text)
        cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio)
        cmd.Parameters.AddWithValue("@FechaFin", fechaFin)
        cmd.Parameters.AddWithValue("@Deporte", ddlDeporte.SelectedValue)
        cmd.Parameters.AddWithValue("@Cancha", txtCancha.Text)
        cmd.Parameters.AddWithValue("@Participantes", participantes)
        cmd.Parameters.AddWithValue("@Categoria", txtCategoria.Text)
        cmd.Parameters.AddWithValue("@Costo", costo)
        cmd.Parameters.AddWithValue("@MetodoPago", ddlMetodoPago.SelectedValue)
        cmd.Parameters.AddWithValue("@EstadoPago", ddlEstadoPago.SelectedValue)
        cmd.Parameters.AddWithValue("@Ubicacion", txtUbicacion.Text)
        cmd.Parameters.AddWithValue("@Servicios", txtServicios.Text)
        cmd.Parameters.AddWithValue("@Duracion", duracion)
        cmd.Parameters.AddWithValue("@Materiales", txtMateriales.Text)
        cmd.Parameters.AddWithValue("@Premios", txtPremios.Text)
        cmd.Parameters.AddWithValue("@Notas", txtNotas.Text)

        cn.Open()
        cmd.ExecuteNonQuery()
        cn.Close()

        Cargar()
        Limpiar()
    End Sub

    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs)
        Cargar()
    End Sub

    Protected Sub gvEventos_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim id As Integer = gvEventos.DataKeys(e.RowIndex).Value

        Dim cmd As New SqlCommand("DELETE FROM Eventos WHERE Id=@Id", cn)
        cmd.Parameters.AddWithValue("@Id", id)

        cn.Open()
        cmd.ExecuteNonQuery()
        cn.Close()

        Cargar()
    End Sub

    Sub Limpiar()
        txtNombreEvento.Text = ""
        txtFechaInicio.Text = ""
        txtFechaFin.Text = ""
        txtCancha.Text = ""
        txtParticipantes.Text = ""
        txtCategoria.Text = ""
        txtCosto.Text = ""
        txtUbicacion.Text = ""
        txtServicios.Text = ""
        txtDuracion.Text = ""
        txtMateriales.Text = ""
        txtPremios.Text = ""
        txtNotas.Text = ""
    End Sub

End Class