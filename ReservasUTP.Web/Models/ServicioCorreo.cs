using System;
using System.IO;
using System.Text;
using ReservasUTP.Config;

namespace ReservasUTP.Models
{
    public class ErrorServicioCorreo : Exception { public ErrorServicioCorreo(string mensaje) : base(mensaje) { } }
    public static class ServicioCorreo
    {
        public static void EnviarConfirmacion(Usuario usuario, Espacio espacio, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin, int idReserva, bool simularFallo = false)
        {
            if (simularFallo) throw new ErrorServicioCorreo("El servidor de correo institucional no respondió temporalmente. La reserva se conservó.");
            Registrar(usuario, "Confirmación de reserva", idReserva, espacio, fecha, horaInicio, horaFin, "Reserva creada correctamente.");
        }
        public static void EnviarModificacion(Usuario usuario, Espacio espacio, Reserva r)
        { Registrar(usuario, "Reserva modificada", r.IdReserva, espacio, r.Fecha, r.HoraInicio, r.HoraFin, "Los datos de la reserva fueron actualizados."); }
        public static void EnviarCancelacion(Usuario usuario, Espacio espacio, Reserva r)
        { Registrar(usuario, "Reserva cancelada", r.IdReserva, espacio, r.Fecha, r.HoraInicio, r.HoraFin, "La reserva fue cancelada y el horario quedó liberado."); }
        private static void Registrar(Usuario u, string asunto, int id, Espacio e, DateTime fecha, TimeSpan hi, TimeSpan hf, string detalle)
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(AppConfig.MailLogPath)); string linea = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] PARA: {1} | ASUNTO: {2} #{3} | Usuario: {4} | Espacio: {5} | Fecha: {6:yyyy-MM-dd} | Horario: {7:hh\\:mm}-{8:hh\\:mm} | {9}{10}", DateTime.Now, u.Correo, asunto, id, u.Nombre, e.Nombre, fecha, hi, hf, detalle, Environment.NewLine); File.AppendAllText(AppConfig.MailLogPath, linea, Encoding.UTF8); } catch {/* notificación no bloqueante */}
        }
    }
}
