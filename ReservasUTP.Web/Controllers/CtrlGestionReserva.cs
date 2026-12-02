using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ReservasUTP.Config;
using ReservasUTP.Models;

namespace ReservasUTP.Controllers
{
    public static class CtrlGestionReserva
    {
        public static Resultado Modificar(int idReserva, int idSolicitante, int idEspacio, DateTime fecha, TimeSpan inicio, TimeSpan fin, string observacion, bool esAdmin)
        {
            var actual = Reserva.ObtenerPorId(idReserva);
            if (actual == null)
                return Resultado.Falla<Resultado>("NO_EXISTE", "La reserva no existe.");
            if (actual.Estado != "Activa")
                return Resultado.Falla<Resultado>("ESTADO", "Solo se pueden modificar reservas activas.");
            if (!esAdmin && actual.IdUsuario != idSolicitante)
                return Resultado.Falla<Resultado>("PERMISO", "No puede modificar reservas de otro usuario.");
            if (fin <= inicio)
                return Resultado.Falla<Resultado>("VALIDACION", "La hora final debe ser posterior a la inicial.");
            if (inicio < new TimeSpan(8, 0, 0) || fin > new TimeSpan(18, 0, 0))
                return Resultado.Falla<Resultado>("VALIDACION", "El horario permitido es 08:00 - 18:00.");
            var espacio = Espacio.ObtenerPorId(idEspacio);
            if (espacio == null || espacio.Estado != "Habilitado")
                return Resultado.Falla<Resultado>("ESPACIO", "El espacio no está habilitado.");
            var usuario = Usuario.ObtenerPorId(actual.IdUsuario);
            if (usuario == null || !usuario.Activo)
                return Resultado.Falla<Resultado>("USUARIO", "El usuario de la reserva está inactivo.");
            if (!AppConfig.ObtenerRolesPermitidos(espacio.Categoria).Contains(usuario.Rol))
                return Resultado.Falla<Resultado>("ROL", "El rol del usuario no puede reservar este tipo de espacio.");
            double duracion = (fin - inicio).TotalHours;
            using (var conn = Db.ObtenerConexion()) using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
            {
                if (Reserva.ValidarSolapamiento(idEspacio, fecha, inicio, fin, conn, tx, idReserva))
                {
                    tx.Rollback();
                    return Resultado.Falla<Resultado>("OCUPADO", "El nuevo horario se superpone con otra reserva activa.");
                }
                int limite = AppConfig.ObtenerLimiteSemanal(usuario.Rol, espacio.Categoria);
                double acumuladas = Reserva.CalcularHorasSemanales(usuario.IdUsuario, espacio.Categoria, fecha, conn, tx, idReserva);
                if (acumuladas + duracion > limite)
                {
                    tx.Rollback();
                    return Resultado.Falla<Resultado>("LIMITE", "La modificación superaría el límite semanal permitido.");
                }
                Reserva.ActualizarReserva(idReserva, idEspacio, fecha, inicio, fin, observacion, conn, tx); tx.Commit();
            }
            var actualizada = Reserva.ObtenerPorId(idReserva);
            ServicioCorreo.EnviarModificacion(usuario, espacio, actualizada);
            return new Resultado { Ok = true };
        }

        public static Resultado Cancelar(int idReserva, int idSolicitante, bool esAdmin, string motivo)
        {
            var r = Reserva.ObtenerPorId(idReserva);
            if (r == null)
                return Resultado.Falla<Resultado>("NO_EXISTE", "La reserva no existe.");
            if (r.Estado != "Activa")
                return Resultado.Falla<Resultado>("ESTADO", "La reserva ya no está activa.");
            if (!esAdmin && r.IdUsuario != idSolicitante)
                return Resultado.Falla<Resultado>("PERMISO", "No puede cancelar reservas de otro usuario.");
            Reserva.Cancelar(idReserva, string.IsNullOrWhiteSpace(motivo) ? "Cancelada desde el sistema" : motivo.Trim());
            var usuario = Usuario.ObtenerPorId(r.IdUsuario);
            var espacio = Espacio.ObtenerPorId(r.IdEspacio);
            if (usuario != null && espacio != null)
                ServicioCorreo.EnviarCancelacion(usuario, espacio, r);
            return new Resultado { Ok = true };
        }
    }
}
