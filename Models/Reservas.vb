Public Class Reserva ' Modelo para representar una reserva de cancha 
    Public Property Id As Integer ' Identificador único de la reserva
    Public Property Nombre As String ' Nombre del cliente que realiza la reserva
    Public Property Apellido1 As String ' Primer apellido del cliente
    Public Property Apellido2 As String ' Segundo apellido del cliente
    Public Property Telefono As String ' Número de teléfono del cliente
    Public Property Email As String ' Correo electrónico del cliente
    Public Property Fecha As Date 'Fecha de la reserva
    Public Property HoraInicio As TimeSpan ' Hora de inicio de la reserva
    Public Property HoraFin As TimeSpan ' Hora de fin de la reserva
    Public Property Duracion As Integer ' Duración de la reserva en horas
    Public Property TipoJuego As String ' Tipo de juego (fútbol, tenis, etc.)
    Public Property TipoCancha As String ' Tipo de cancha (césped, sintética, etc.)
    Public Property TipoDia As String ' Tipo de día (entre semana, fin de semana, festivo)
    Public Property MontoCancha As Decimal ' Monto a pagar por la cancha
    Public Property MontoPago As Decimal ' Monto total a pagar por la reserva
    Public Property TipoPago As String ' Tipo de pago (efectivo, tarjeta, etc.)
End Class