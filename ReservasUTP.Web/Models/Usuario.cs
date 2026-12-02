using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ReservasUTP.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        private const string SelectBase =
            "SELECT id_usuario, cedula, nombre, correo, rol, activo, fecha_creacion FROM dbo.Usuario ";

        public static Usuario Autenticar(string cedula, string clave)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT id_usuario, cedula, nombre, correo, password_hash, rol, activo, fecha_creacion " +
                "FROM dbo.Usuario WHERE cedula=@c", conn))
            {
                cmd.Parameters.Add("@c", SqlDbType.NVarChar, 20).Value = (cedula ?? "").Trim();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read() || !rd.GetBoolean(6)) return null;
                    if (!Seguridad.VerifyPassword(clave ?? "", rd.GetString(4))) return null;
                    return new Usuario
                    {
                        IdUsuario = rd.GetInt32(0),
                        Cedula = rd.GetString(1),
                        Nombre = rd.GetString(2),
                        Correo = rd.GetString(3),
                        Rol = rd.GetString(5),
                        Activo = rd.GetBoolean(6),
                        FechaCreacion = rd.GetDateTime(7)
                    };
                }
            }
        }

        public static Usuario ObtenerPorId(int idUsuario)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(SelectBase + "WHERE id_usuario=@id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                using (var rd = cmd.ExecuteReader()) return rd.Read() ? Mapear(rd) : null;
            }
        }

        public static List<Usuario> ObtenerTodos(string filtro = null)
        {
            var lista = new List<Usuario>();
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(SelectBase +
                "WHERE (@f=N'' OR cedula LIKE N'%'+@f+N'%' OR nombre LIKE N'%'+@f+N'%' OR correo LIKE N'%'+@f+N'%') " +
                "ORDER BY activo DESC, rol, nombre", conn))
            {
                cmd.Parameters.Add("@f", SqlDbType.NVarChar, 100).Value = (filtro ?? "").Trim();
                using (var rd = cmd.ExecuteReader()) while (rd.Read()) lista.Add(Mapear(rd));
            }
            return lista;
        }

        public static int Crear(string cedula, string nombre, string correo, string rol, string clave)
        {
            if (string.IsNullOrWhiteSpace(cedula) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("Cédula, nombre y correo son obligatorios.");
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 6)
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");

            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Usuario(cedula,nombre,correo,password_hash,rol,activo) " +
                "OUTPUT INSERTED.id_usuario VALUES(@c,@n,@e,@h,@r,1)", conn))
            {
                cmd.Parameters.Add("@c", SqlDbType.NVarChar, 20).Value = cedula.Trim();
                cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = nombre.Trim();
                cmd.Parameters.Add("@e", SqlDbType.NVarChar, 150).Value = correo.Trim();
                cmd.Parameters.Add("@h", SqlDbType.NVarChar, 300).Value = Seguridad.HashPassword(clave);
                cmd.Parameters.Add("@r", SqlDbType.NVarChar, 30).Value = rol;
                return (int)cmd.ExecuteScalar();
            }
        }

        public static void Actualizar(int id, string cedula, string nombre, string correo, string rol, string nuevaClave)
        {
            if (string.IsNullOrWhiteSpace(cedula) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("Cédula, nombre y correo son obligatorios.");
            if (!string.IsNullOrWhiteSpace(nuevaClave) && nuevaClave.Length < 6)
                throw new ArgumentException("La nueva contraseña debe tener al menos 6 caracteres.");
            if (string.IsNullOrWhiteSpace(rol))
                throw new ArgumentException("Debe seleccionar un rol.");

            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Usuario SET cedula=@c,nombre=@n,correo=@e,rol=@r " +
                (string.IsNullOrWhiteSpace(nuevaClave) ? "" : ",password_hash=@h ") +
                "WHERE id_usuario=@id", conn))
            {
                cmd.Parameters.Add("@c", SqlDbType.NVarChar, 20).Value = cedula.Trim();
                cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = nombre.Trim();
                cmd.Parameters.Add("@e", SqlDbType.NVarChar, 150).Value = correo.Trim();
                cmd.Parameters.Add("@r", SqlDbType.NVarChar, 30).Value = rol;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                if (!string.IsNullOrWhiteSpace(nuevaClave))
                    cmd.Parameters.Add("@h", SqlDbType.NVarChar, 300).Value = Seguridad.HashPassword(nuevaClave);
                cmd.ExecuteNonQuery();
            }
        }

        public static void CambiarActivo(int id, bool activo)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE dbo.Usuario SET activo=@a WHERE id_usuario=@id", conn))
            {
                cmd.Parameters.Add("@a", SqlDbType.Bit).Value = activo;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }

        public static string VerificarRol(int idUsuario)
        {
            var u = ObtenerPorId(idUsuario);
            return u != null && u.Activo ? u.Rol : null;
        }

        private static Usuario Mapear(SqlDataReader rd)
        {
            return new Usuario
            {
                IdUsuario = rd.GetInt32(0),
                Cedula = rd.GetString(1),
                Nombre = rd.GetString(2),
                Correo = rd.GetString(3),
                Rol = rd.GetString(4),
                Activo = rd.GetBoolean(5),
                FechaCreacion = rd.GetDateTime(6)
            };
        }
    }
}
