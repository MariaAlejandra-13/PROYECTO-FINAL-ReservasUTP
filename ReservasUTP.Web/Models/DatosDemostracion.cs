using System;
using System.Data;
using System.Data.SqlClient;
using ReservasUTP.Config;

namespace ReservasUTP.Models
{
    // Datos semilla 
    internal static class DatosDemostracion
    {
        public static void Cargar(SqlConnection conn)
        {
            using (var tx = conn.BeginTransaction())
            {
                object[,] usuarios =
                {
                    { "1-1-1",       "Carlos Mendoza (Demo)", "carlos.mendoza@utp.ac.pa",   "utp2026",     AppConfig.RolRegular },
                    { "8-1028-886",  "Justin Okada",          "justin.okada@utp.ac.pa",     "tesista2026", AppConfig.RolTesista },
                    { "8-1027-2456", "Gabriel Jimenez",       "gabriel.jimenez@utp.ac.pa",  "clave2026",   AppConfig.RolRegular },
                    { "8-1027-1450", "Maria Townshend",       "maria.townshend@utp.ac.pa",  "tesista2026", AppConfig.RolTesista },
                    { "8-969-172",   "Neo Aji",               "neo.aji@utp.ac.pa",          "clave2026",   AppConfig.RolRegular },
                    { "8-500-101",   "Ing. Elba Valderrama",  "elba.valderrama@utp.ac.pa",  "docente2026", AppConfig.RolDocente },
                    { "8-400-202",   "Lic. Roberto Salas",    "roberto.salas@utp.ac.pa",    "admin2026",   AppConfig.RolAdministrador }
                };

                for (int i = 0; i < usuarios.GetLength(0); i++)
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.Usuario (cedula,nombre,correo,password_hash,rol,activo) " +
                        "VALUES (@c,@n,@m,@h,@r,1)", conn, tx))
                    {
                        cmd.Parameters.Add("@c", SqlDbType.NVarChar, 20).Value = usuarios[i, 0];
                        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = usuarios[i, 1];
                        cmd.Parameters.Add("@m", SqlDbType.NVarChar, 150).Value = usuarios[i, 2];
                        cmd.Parameters.Add("@h", SqlDbType.NVarChar, 300).Value = Seguridad.HashPassword((string)usuarios[i, 3]);
                        cmd.Parameters.Add("@r", SqlDbType.NVarChar, 30).Value = usuarios[i, 4];
                        cmd.ExecuteNonQuery();
                    }
                }

                // Se mantienen exactamente los mismos espacios/nombres/categorías/estados originales.
                object[,] espacios =
                {
                    { "Salón - 1 (Estudio)", AppConfig.CatBiblioteca, 6, "Pizarra acrílica, Wi-Fi institucional, toma corriente", "Habilitado", "Sala silenciosa para trabajo individual o grupal.", "Biblioteca FISC - Nivel 1", 22m, true, true, true, "https://images.pexels.com/photos/35530601/pexels-photo-35530601.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Salón - 2 (Estudio)", AppConfig.CatBiblioteca, 6, "Pizarra acrílica, pantalla LED 43 pulgadas", "Habilitado", "Sala de estudio con pantalla para reuniones académicas.", "Biblioteca FISC - Nivel 1", 24m, true, true, true, "https://images.pexels.com/photos/35530601/pexels-photo-35530601.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Salón - 3 (Estudio)", AppConfig.CatBiblioteca, 8, "Mesa grupal, proyector, aire acondicionado", "Habilitado", "Sala amplia para grupos de estudio y presentaciones pequeñas.", "Biblioteca FISC - Nivel 2", 30m, true, true, true, "https://images.pexels.com/photos/35530601/pexels-photo-35530601.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Salón - 4 (Estudio)", AppConfig.CatBiblioteca, 8, "Mesa grupal, pantalla inteligente, pizarra", "Habilitado", "Sala colaborativa para estudio y reuniones de proyecto.", "Biblioteca FISC - Nivel 2", 32m, true, true, true, "https://images.pexels.com/photos/35530601/pexels-photo-35530601.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Salón de Cómputo Biblioteca", AppConfig.CatBiblioteca, 20, "20 PCs de escritorio, software académico, Wi-Fi", "Habilitado", "Laboratorio de cómputo de uso académico.", "Biblioteca FISC - Nivel 2", 65m, true, true, true, "https://images.pexels.com/photos/35571660/pexels-photo-35571660.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Cubículo de Tesis A-01", AppConfig.CatTesis, 2, "Escritorio doble, monitor externo, lámpara, silencio", "Habilitado", "Cubículo privado para concentración y trabajo de tesis.", "Área de Tesis - A", 12m, true, true, true, "https://images.pexels.com/photos/4307568/pexels-photo-4307568.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Cubículo de Tesis A-02", AppConfig.CatTesis, 2, "Escritorio doble, pizarra de vidrio, Wi-Fi", "Habilitado", "Cubículo privado para estudiantes tesistas.", "Área de Tesis - A", 12m, true, true, true, "https://images.pexels.com/photos/4307568/pexels-photo-4307568.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Aula 3-104 (Edificio 3)", AppConfig.CatAulas, 35, "Proyector multimedia, pizarra, sistema de audio", "Habilitado", "Aula equipada para clases y reuniones académicas.", "Edificio 3 - Salón 104", 70m, true, true, true, "https://images.pexels.com/photos/6980997/pexels-photo-6980997.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Laboratorio Sistemas 3-201", AppConfig.CatAulas, 30, "30 estaciones de trabajo, proyector, red LAN", "Habilitado", "Laboratorio de informática para actividades académicas.", "Edificio 3 - Laboratorio 201", 78m, true, true, true, "https://images.pexels.com/photos/35571660/pexels-photo-35571660.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Cancha Multiuso Techada", AppConfig.CatGimnasio, 40, "Tableros baloncesto, red voleibol, marcador", "Habilitado", "Cancha techada para actividades deportivas universitarias.", "Complejo Deportivo", 420m, true, false, false, "https://images.pexels.com/photos/4946389/pexels-photo-4946389.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Área de Pesas y Cardio", AppConfig.CatGimnasio, 25, "Máquinas cardiovasculares, mancuernas, colchonetas", "Habilitado", "Zona de entrenamiento con equipos de pesas y cardio.", "Complejo Deportivo", 180m, true, true, true, "Images\\pesas.png" },
                    { "Salón de Ensayo Musical 1", AppConfig.CatMusica, 15, "Acústica tratada, piano vertical, atriles, consola", "Habilitado", "Sala acondicionada para práctica y ensayo musical.", "Área Cultural", 55m, true, true, true, "https://images.pexels.com/photos/32218646/pexels-photo-32218646.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Auditorio Principal FISC", AppConfig.CatAuditorios, 250, "Sistema de sonido envolvente, proyector láser, podio", "Habilitado", "Auditorio para conferencias, presentaciones y actos institucionales.", "Edificio FISC", 260m, true, true, true, "https://images.pexels.com/photos/20059731/pexels-photo-20059731.jpeg?auto=compress&cs=tinysrgb&w=1200" },
                    { "Salón - 5 (Mantenimiento)", AppConfig.CatBiblioteca, 6, "En remodelación eléctrica temporal", "Inhabilitado", "Espacio temporalmente fuera de servicio por mantenimiento.", "Biblioteca FISC - Nivel 2", 24m, true, true, true, "https://images.pexels.com/photos/6980997/pexels-photo-6980997.jpeg?auto=compress&cs=tinysrgb&w=1200" }
                };

                for (int i = 0; i < espacios.GetLength(0); i++)
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.Espacio (nombre,categoria,capacidad,equipamiento,estado,descripcion,ubicacion,tamano_m2,wifi,enchufes,aire_acondicionado,imagen) " +
                        "VALUES (@n,@c,@cap,@eq,@est,@d,@u,@m,@w,@en,@aa,@img)", conn, tx))
                    {
                        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = espacios[i, 0];
                        cmd.Parameters.Add("@c", SqlDbType.NVarChar, 50).Value = espacios[i, 1];
                        cmd.Parameters.Add("@cap", SqlDbType.Int).Value = espacios[i, 2];
                        cmd.Parameters.Add("@eq", SqlDbType.NVarChar, 500).Value = espacios[i, 3];
                        cmd.Parameters.Add("@est", SqlDbType.NVarChar, 20).Value = espacios[i, 4];
                        cmd.Parameters.Add("@d", SqlDbType.NVarChar, 1000).Value = espacios[i, 5];
                        cmd.Parameters.Add("@u", SqlDbType.NVarChar, 150).Value = espacios[i, 6];
                        var pm = cmd.Parameters.Add("@m", SqlDbType.Decimal); pm.Precision = 8; pm.Scale = 2; pm.Value = espacios[i, 7];
                        cmd.Parameters.Add("@w", SqlDbType.Bit).Value = espacios[i, 8];
                        cmd.Parameters.Add("@en", SqlDbType.Bit).Value = espacios[i, 9];
                        cmd.Parameters.Add("@aa", SqlDbType.Bit).Value = espacios[i, 10];
                        cmd.Parameters.Add("@img", SqlDbType.NVarChar, 255).Value = espacios[i, 11];
                        cmd.ExecuteNonQuery();
                    }
                }

                // Reservas iniciales originales del 19-oct-2026.
                int[,] reservas =
                {
                    { 3, 4,  8,  9 }, { 3, 1, 10, 11 }, { 5, 3, 10, 11 }, { 3, 1, 11, 12 },
                    { 5, 1, 12, 13 }, { 3, 2, 13, 14 }, { 5, 3, 13, 14 }
                };
                for (int i = 0; i < reservas.GetLength(0); i++)
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.Reserva (id_usuario,id_espacio,fecha,hora_inicio,hora_fin,estado) " +
                        "VALUES (@u,@e,@f,@hi,@hf,N'Activa')", conn, tx))
                    {
                        cmd.Parameters.Add("@u", SqlDbType.Int).Value = reservas[i, 0];
                        cmd.Parameters.Add("@e", SqlDbType.Int).Value = reservas[i, 1];
                        cmd.Parameters.Add("@f", SqlDbType.Date).Value = new DateTime(2026, 10, 19);
                        cmd.Parameters.Add("@hi", SqlDbType.Time).Value = new TimeSpan(reservas[i, 2], 0, 0);
                        cmd.Parameters.Add("@hf", SqlDbType.Time).Value = new TimeSpan(reservas[i, 3], 0, 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }
    }
}
