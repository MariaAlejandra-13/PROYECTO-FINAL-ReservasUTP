using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ReservasUTP.Models
{
    public class Espacio
    {
        public int IdEspacio { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public int Capacidad { get; set; }
        public string Equipamiento { get; set; }
        public string Estado { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public decimal TamanoM2 { get; set; }
        public bool Wifi { get; set; }
        public bool Enchufes { get; set; }
        public bool AireAcondicionado { get; set; }
        public string Imagen { get; set; }

        private const string SelectBase =
            "SELECT id_espacio,nombre,categoria,capacidad,equipamiento,estado," +
            "ISNULL(descripcion,N''),ISNULL(ubicacion,N''),ISNULL(tamano_m2,0),wifi,enchufes,aire_acondicionado,ISNULL(imagen,N'') FROM dbo.Espacio ";

        public static List<Espacio> ObtenerHabilitados() { return Obtener(false); }
        public static List<Espacio> ObtenerTodos() { return Obtener(true); }

        private static List<Espacio> Obtener(bool incluirInhabilitados)
        {
            var lista = new List<Espacio>();
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(SelectBase + (incluirInhabilitados ? "" : "WHERE estado=N'Habilitado' ") + "ORDER BY categoria,nombre", conn))
            using (var rd = cmd.ExecuteReader()) while (rd.Read()) lista.Add(Mapear(rd));
            return lista;
        }

        public static Espacio ObtenerPorId(int id)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(SelectBase + "WHERE id_espacio=@id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                using (var rd = cmd.ExecuteReader()) return rd.Read() ? Mapear(rd) : null;
            }
        }

        public static string ObtenerEstado(int id)
        {
            var e = ObtenerPorId(id); return e == null ? null : e.Estado;
        }
        public static bool SigueHabilitado(int id) { return ObtenerEstado(id) == "Habilitado"; }

        public static int Crear(Espacio e)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT dbo.Espacio(nombre,categoria,capacidad,equipamiento,estado,descripcion,ubicacion,tamano_m2,wifi,enchufes,aire_acondicionado,imagen) " +
                "OUTPUT INSERTED.id_espacio VALUES(@n,@c,@cap,@eq,@est,@d,@u,@m,@w,@en,@aa,@img)", conn))
            {
                CargarParametros(cmd, e); return (int)cmd.ExecuteScalar();
            }
        }

        public static void Actualizar(Espacio e)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Espacio SET nombre=@n,categoria=@c,capacidad=@cap,equipamiento=@eq,estado=@est," +
                "descripcion=@d,ubicacion=@u,tamano_m2=@m,wifi=@w,enchufes=@en,aire_acondicionado=@aa,imagen=@img WHERE id_espacio=@id", conn))
            {
                CargarParametros(cmd, e); cmd.Parameters.Add("@id", SqlDbType.Int).Value = e.IdEspacio; cmd.ExecuteNonQuery();
            }
        }

        public static void CambiarEstado(int id, string estado)
        {
            using (var conn = Db.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE dbo.Espacio SET estado=@e WHERE id_espacio=@id", conn))
            { cmd.Parameters.Add("@e", SqlDbType.NVarChar, 20).Value = estado; cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; cmd.ExecuteNonQuery(); }
        }

        private static void CargarParametros(SqlCommand cmd, Espacio e)
        {
            cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = e.Nombre.Trim();
            cmd.Parameters.Add("@c", SqlDbType.NVarChar, 50).Value = e.Categoria.Trim();
            cmd.Parameters.Add("@cap", SqlDbType.Int).Value = e.Capacidad;
            cmd.Parameters.Add("@eq", SqlDbType.NVarChar, 500).Value = (object)(e.Equipamiento ?? "");
            cmd.Parameters.Add("@est", SqlDbType.NVarChar, 20).Value = e.Estado ?? "Habilitado";
            cmd.Parameters.Add("@d", SqlDbType.NVarChar, 1000).Value = (object)(e.Descripcion ?? "");
            cmd.Parameters.Add("@u", SqlDbType.NVarChar, 150).Value = (object)(e.Ubicacion ?? "");
            var pm = cmd.Parameters.Add("@m", SqlDbType.Decimal); pm.Precision = 8; pm.Scale = 2; pm.Value = e.TamanoM2;
            cmd.Parameters.Add("@w", SqlDbType.Bit).Value = e.Wifi;
            cmd.Parameters.Add("@en", SqlDbType.Bit).Value = e.Enchufes;
            cmd.Parameters.Add("@aa", SqlDbType.Bit).Value = e.AireAcondicionado;
            cmd.Parameters.Add("@img", SqlDbType.NVarChar, 255).Value = (object)(e.Imagen ?? "");
        }

        private static Espacio Mapear(SqlDataReader rd)
        {
            return new Espacio
            {
                IdEspacio = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                Categoria = rd.GetString(2),
                Capacidad = rd.GetInt32(3),
                Equipamiento = rd.IsDBNull(4) ? "" : rd.GetString(4),
                Estado = rd.GetString(5),
                Descripcion = rd.GetString(6),
                Ubicacion = rd.GetString(7),
                TamanoM2 = rd.GetDecimal(8),
                Wifi = rd.GetBoolean(9),
                Enchufes = rd.GetBoolean(10),
                AireAcondicionado = rd.GetBoolean(11),
                Imagen = rd.GetString(12)
            };
        }
    }
}
