Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class Reservas
    Inherits System.Web.UI.Page

    Dim connString As String = ConfigurationManager.ConnectionStrings("CanchasDBConnectionString").ConnectionString

    '  CARGAR DATOS
    Public Sub CargarReservas()
        Using conn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("SELECT * FROM Reservas", conn)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)
            gvReservas.DataSource = dt
            gvReservas.DataBind()
        End Using
    End Sub

    ' PAGE LOAD
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarReservas()
        End If
    End Sub

    '  CALCULAR MONTO AUTOMÁTICO
    Protected Sub CalcularMonto(sender As Object, e As EventArgs)
        Select Case ddlJuego.SelectedValue
            Case "Fut5"
                txtMontoCancha.Text = "22000"
            Case "Fut6"
                txtMontoCancha.Text = "26500"
            Case "Fut9", "Fut11"
                txtMontoCancha.Text = "100000"
            Case "Baloncesto"
                txtMontoCancha.Text = "5000"
            Case "Tennis"
                txtMontoCancha.Text = "8000"
            Case "Padel", "Voleybol"
                txtMontoCancha.Text = "10000"
        End Select
    End Sub

    ' GUARDAR
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Using conn As New SqlConnection(connString)

            Dim query As String = "INSERT INTO Reservas 
            (Nombre, Apellido1, Apellido2, Telefono, Email, Fecha, HoraInicio, HoraFin, Duracion,
             TipoJuego, TipoCancha, TipoDia, MontoCancha, MontoPago, TipoPago)
            VALUES
            (@Nombre, @Apellido1, @Apellido2, @Telefono, @Email, @Fecha, @HoraInicio, @HoraFin, @Duracion,
             @TipoJuego, @TipoCancha, @TipoDia, @MontoCancha, @MontoPago, @TipoPago)"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@Apellido1", txtApellido1.Text)
            cmd.Parameters.AddWithValue("@Apellido2", txtApellido2.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)

            cmd.Parameters.AddWithValue("@Fecha", Convert.ToDateTime(txtFecha.Text))
            cmd.Parameters.AddWithValue("@HoraInicio", TimeSpan.Parse(txtHoraInicio.Text))
            cmd.Parameters.AddWithValue("@HoraFin", TimeSpan.Parse(txtHoraFin.Text))
            cmd.Parameters.AddWithValue("@Duracion", Convert.ToInt32(txtDuracion.Text))

            cmd.Parameters.AddWithValue("@TipoJuego", ddlJuego.SelectedValue)
            cmd.Parameters.AddWithValue("@TipoCancha", ddlCancha.SelectedValue)
            cmd.Parameters.AddWithValue("@TipoDia", ddlDia.SelectedValue)

            cmd.Parameters.AddWithValue("@MontoCancha", Convert.ToDecimal(txtMontoCancha.Text))
            cmd.Parameters.AddWithValue("@MontoPago", Convert.ToDecimal(txtMontoPago.Text))
            cmd.Parameters.AddWithValue("@TipoPago", ddlPago.SelectedValue)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        Limpiar()
        CargarReservas()
    End Sub

    '  CONSULTAR
    Protected Sub Consultar_Click(sender As Object, e As EventArgs)
        CargarReservas()
    End Sub

    ' LIMPIAR
    Public Sub Limpiar()
        txtNombre.Text = ""
        txtApellido1.Text = ""
        txtApellido2.Text = ""
        txtTelefono.Text = ""
        txtEmail.Text = ""
        txtFecha.Text = ""
        txtHoraInicio.Text = ""
        txtHoraFin.Text = ""
        txtDuracion.Text = ""
        txtMontoCancha.Text = ""
        txtMontoPago.Text = ""

        ddlJuego.SelectedIndex = 0
        ddlCancha.SelectedIndex = 0
        ddlDia.SelectedIndex = 0
        ddlPago.SelectedIndex = 0
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub

    ' ELIMINAR
    Protected Sub gvReservas_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvReservas.RowDeleting
        Dim id As Integer = Convert.ToInt32(gvReservas.DataKeys(e.RowIndex).Value)

        Using conn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("DELETE FROM Reservas WHERE Id=@Id", conn)
            cmd.Parameters.AddWithValue("@Id", id)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        CargarReservas()
    End Sub

End Class