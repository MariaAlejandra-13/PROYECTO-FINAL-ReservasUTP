using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ReservasUTP.Models
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdUsuario { get; set; }
        public int IdEspacio { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string Estado { get; set; }
        public string Observacion { get; set; }
        public string UsuarioNombre { get; set; }
        public string EspacioNombre { get; set; }
        public string Categoria { get; set; }
        public double DuracionHoras { get { return (HoraFin - HoraInicio).TotalHours; } }

        private const string SelectBase =
            "SELECT r.id_reserva,r.id_usuario,r.id_espacio,r.fecha,r.hora_inicio,r.hora_fin,r.fecha_registro," +
            "r.fecha_modificacion,r.estado,ISNULL(r.observacion,N''),u.nombre,e.nombre,e.categoria " +
            "FROM dbo.Reserva r JOIN dbo.Usuario u ON r.id_usuario=u.id_usuario JOIN dbo.Espacio e ON r.id_espacio=e.id_espacio ";

        public static Reserva ObtenerPorId(int id)
        {
            using (var conn = Db.ObtenerConexion()) using (var cmd = new SqlCommand(SelectBase + "WHERE r.id_reserva=@id", conn))
            { cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; using (var rd = cmd.ExecuteReader()) return rd.Read() ? Mapear(rd) : null; }
        }
        public static List<Reserva> ObtenerReservas(int idEspacio, DateTime fecha) { return ObtenerReservasRango(idEspacio, fecha, fecha); }
        public static List<Reserva> ObtenerReservasRango(int idEspacio, DateTime desde, DateTime hasta)
        {
            using (var conn = Db.ObtenerConexion()) using (var cmd = new SqlCommand(SelectBase + "WHERE r.id_espacio=@e AND r.fecha BETWEEN @d AND @h AND r.estado=N'Activa' ORDER BY r.fecha,r.hora_inicio", conn))
            { cmd.Parameters.Add("@e", SqlDbType.Int).Value = idEspacio; cmd.Parameters.Add("@d", SqlDbType.Date).Value = desde.Date; cmd.Parameters.Add("@h", SqlDbType.Date).Value = hasta.Date; return Leer(cmd); }
        }
        public static List<Reserva> ObtenerMisReservas(int idUsuario)
        {
            using (var conn = Db.ObtenerConexion()) using (var cmd = new SqlCommand(SelectBase + "WHERE r.id_usuario=@u ORDER BY r.fecha DESC,r.hora_inicio DESC", conn))
            { cmd.Parameters.Add("@u", SqlDbType.Int).Value = idUsuario; return Leer(cmd); }
        }
        public static List<Reserva> ObtenerTodas()
        {
            using (var conn = Db.ObtenerConexion()) using (var cmd = new SqlCommand(SelectBase + "ORDER BY r.fecha DESC,r.hora_inicio DESC", conn)) return Leer(cmd);
        }

        public static bool ValidarSolapamiento(int idEspacio, DateTime fecha, TimeSpan inicio, TimeSpan fin, SqlConnection conn, SqlTransaction tx, int excluirReservaId = 0)
        {
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Reserva WITH (UPDLOCK,HOLDLOCK) WHERE id_espacio=@e AND fecha=@f AND estado=N'Activa' AND hora_inicio<@hf AND hora_fin>@hi AND id_reserva<>@x", conn, tx))
            { cmd.Parameters.Add("@e", SqlDbType.Int).Value = idEspacio; cmd.Parameters.Add("@f", SqlDbType.Date).Value = fecha.Date; cmd.Parameters.Add("@hi", SqlDbType.Time).Value = inicio; cmd.Parameters.Add("@hf", SqlDbType.Time).Value = fin; cmd.Parameters.Add("@x", SqlDbType.Int).Value = excluirReservaId; return (int)cmd.ExecuteScalar() > 0; }
        }

        public static double CalcularHorasSemanales(int idUsuario, string categoria, DateTime fecha, SqlConnection conn, SqlTransaction tx, int excluirReservaId = 0)
        {
            var inicio = InicioSemana(fecha);
            using (var cmd = new SqlCommand("SELECT ISNULL(SUM(DATEDIFF(MINUTE,r.hora_inicio,r.hora_fin)),0) FROM dbo.Reserva r WITH (UPDLOCK,HOLDLOCK) JOIN dbo.Espacio e ON r.id_espacio=e.id_espacio WHERE r.id_usuario=@u AND e.categoria=@c AND r.fecha BETWEEN @d AND @h AND r.estado=N'Activa' AND r.id_reserva<>@x", conn, tx))
            { cmd.Parameters.Add("@u", SqlDbType.Int).Value = idUsuario; cmd.Parameters.Add("@c", SqlDbType.NVarChar, 50).Value = categoria; cmd.Parameters.Add("@d", SqlDbType.Date).Value = inicio; cmd.Parameters.Add("@h", SqlDbType.Date).Value = inicio.AddDays(6); cmd.Parameters.Add("@x", SqlDbType.Int).Value = excluirReservaId; return Convert.ToInt32(cmd.ExecuteScalar()) / 60.0; }
        }

        public static int CrearReserva(int idUsuario, int idEspacio, DateTime fecha, TimeSpan inicio, TimeSpan fin, SqlConnection conn, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand("INSERT dbo.Reserva(id_usuario,id_espacio,fecha,hora_inicio,hora_fin,estado) OUTPUT INSERTED.id_reserva VALUES(@u,@e,@f,@hi,@hf,N'Activa')", conn, tx))
            { cmd.Parameters.Add("@u", SqlDbType.Int).Value = idUsuario; cmd.Parameters.Add("@e", SqlDbType.Int).Value = idEspacio; cmd.Parameters.Add("@f", SqlDbType.Date).Value = fecha.Date; cmd.Parameters.Add("@hi", SqlDbType.Time).Value = inicio; cmd.Parameters.Add("@hf", SqlDbType.Time).Value = fin; return (int)cmd.ExecuteScalar(); }
        }

        public static void ActualizarReserva(int id, int idEspacio, DateTime fecha, TimeSpan inicio, TimeSpan fin, string observacion, SqlConnection conn, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand("UPDATE dbo.Reserva SET id_espacio=@e,fecha=@f,hora_inicio=@hi,hora_fin=@hf,observacion=@o,fecha_modificacion=SYSDATETIME() WHERE id_reserva=@id AND estado=N'Activa'", conn, tx))
            { cmd.Parameters.Add("@e", SqlDbType.Int).Value = idEspacio; cmd.Parameters.Add("@f", SqlDbType.Date).Value = fecha.Date; cmd.Parameters.Add("@hi", SqlDbType.Time).Value = inicio; cmd.Parameters.Add("@hf", SqlDbType.Time).Value = fin; cmd.Parameters.Add("@o", SqlDbType.NVarChar, 300).Value = (object)(observacion ?? ""); cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; cmd.ExecuteNonQuery(); }
        }

        public static void Cancelar(int id, string motivo)
        {
            using (var conn = Db.ObtenerConexion()) using (var cmd = new SqlCommand("UPDATE dbo.Reserva SET estado=N'Cancelada',observacion=@o,fecha_modificacion=SYSDATETIME() WHERE id_reserva=@id AND estado=N'Activa'", conn))
            { cmd.Parameters.Add("@o", SqlDbType.NVarChar, 300).Value = (object)(motivo ?? "Cancelada por el usuario"); cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; cmd.ExecuteNonQuery(); }
        }

        public static DateTime InicioSemana(DateTime fecha) { int delta = ((int)fecha.DayOfWeek + 6) % 7; return fecha.Date.AddDays(-delta); }

        private static List<Reserva> Leer(SqlCommand cmd)
        {
            var lista = new List<Reserva>(); using (var rd = cmd.ExecuteReader()) while (rd.Read()) lista.Add(Mapear(rd)); return lista;
        }
        private static Reserva Mapear(SqlDataReader rd)
        {
            return new Reserva { IdReserva = rd.GetInt32(0), IdUsuario = rd.GetInt32(1), IdEspacio = rd.GetInt32(2), Fecha = rd.GetDateTime(3), HoraInicio = rd.GetTimeSpan(4), HoraFin = rd.GetTimeSpan(5), FechaRegistro = rd.GetDateTime(6), FechaModificacion = rd.IsDBNull(7) ? (DateTime?)null : rd.GetDateTime(7), Estado = rd.GetString(8), Observacion = rd.GetString(9), UsuarioNombre = rd.GetString(10), EspacioNombre = rd.GetString(11), Categoria = rd.GetString(12) };
        }
    }
}
