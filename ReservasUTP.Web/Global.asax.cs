using System;
using System.Web;
using ReservasUTP.Models;
namespace ReservasUTP.Web
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Se conserva la BD existente; no se hace reset de datos.
            Db.Inicializar(false);
        }
    }
}