Public Class Eventos ' Modelo para representar un evento deportivo

    Public Property IdEvento As Integer ' Identificador único del evento
    Public Property NombreEvento As String ' Nombre del evento deportivo
    Public Property FechaInicio As DateTime 'Fecha y hora de inicio del evento
    Public Property FechaFin As DateTime 'Fecha y hora de fin del evento
    Public Property Deporte As String 'Tipo de deporte (fútbol, tenis, etc.)
    Public Property Cancha As String 'Cancha donde se realizará el evento
    Public Property Participantes As String 'Lista de participantes o equipos inscritos
    Public Property Capitan As String 'Nombre del capitán o representante del equipo
    Public Property MaxParticipantes As Integer 'Número máximo de participantes o equipos permitidos
    Public Property Categoria As String 'Categoría del evento (juvenil, amateur, profesional, etc.)
    Public Property Costo As Decimal ' Costo de inscripción para participar en el evento
    Public Property MetodoPago As String ' Método de pago utilizado para la inscripción (efectivo, tarjeta, etc.)
    Public Property EstadoPago As String ' Estado del pago (pendiente, pagado, cancelado)
    Public Property Ubicacion As String ' Ubicación del evento (dirección, ciudad, etc.)
    Public Property Servicios As String ' Servicios adicionales incluidos en el evento (alquiler de equipo, entrenador, etc.)
    Public Property Duracion As String ' Duración estimada del evento (en horas, días, etc.)
    Public Property Materiales As String ' Materiales necesarios para participar en el evento (balones, raquetas, etc.)
    Public Property Premios As String ' Premios o reconocimientos para los ganadores del evento
    Public Property Snacks As String ' Información sobre snacks o alimentos disponibles durante el evento
    Public Property Reglamento As String ' Reglamento o normas específicas para participar en el evento
    Public Property Notas As String ' Notas adicionales o comentarios sobre el evento

End Class