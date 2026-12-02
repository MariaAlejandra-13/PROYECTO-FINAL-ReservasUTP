using System;
using System.Web;
using System.Web.UI;
using ReservasUTP.Models;
namespace ReservasUTP.Web
{
    public class WebBase : Page
    {
        public Usuario UsuarioActual { get; private set; }
        public bool EsAdmin { get { return UsuarioActual != null && UsuarioActual.Rol == "Administrador"; } }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            // La identidad es individual por sesión. No reutilizar CtrlAuth.UsuarioActual (static).
            if (Session != null) ViewStateUserKey = Session.SessionID;
            if (Request.Url.AbsolutePath.EndsWith("Login.aspx", StringComparison.OrdinalIgnoreCase)) return;
            int id = 0;
            if (Session == null || Session["UsuarioId"] == null || !int.TryParse(Session["UsuarioId"].ToString(), out id)) { Response.Redirect("~/Login.aspx", true); return; }
            UsuarioActual = Usuario.ObtenerPorId(id);
            if (UsuarioActual == null || !UsuarioActual.Activo) { Session.Clear(); Response.Redirect("~/Login.aspx", true); }
        }
        protected void RequiereAdmin() { if (!EsAdmin) { Response.Redirect("~/Catalogo.aspx", true); } }
        protected static int IdQuery(string key) { int value; return int.TryParse(HttpContext.Current.Request.QueryString[key], out value) && value > 0 ? value : 0; }
        protected void Aviso(System.Web.UI.WebControls.Label lbl, string msg, bool ok = false)
        {
            lbl.Visible = true; lbl.CssClass = ok ? "alert alert-ok" : "alert alert-error"; lbl.Text = HttpUtility.HtmlEncode(msg);
        }
    }
    public static class WebUtil
    {
        public static string H(object value) { return HttpUtility.HtmlEncode(Convert.ToString(value) ?? ""); }
        public static string UrlImagen(string path)
        {
            var p = (path ?? "").Trim().Replace('\\', '/');
            Uri uri;
            if (Uri.TryCreate(p, UriKind.Absolute, out uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)) return p;
            if (p.StartsWith("Images/", StringComparison.OrdinalIgnoreCase) && p.IndexOf("..", StringComparison.Ordinal) < 0 && p.IndexOf(':') < 0)
                return VirtualPathUtility.ToAbsolute("~/" + p);
            return VirtualPathUtility.ToAbsolute("~/Images/espacio_default.png");
        }
        public static string Numero(object n) { return Convert.ToString(n, System.Globalization.CultureInfo.InvariantCulture); }
        public static string Fecha(DateTime d) { return d.ToString("yyyy-MM-dd"); }
        public static string Hora(TimeSpan t) { return t.ToString(@"hh\:mm"); }
        public static string FechaHora(DateTime d) { return d.ToString("dd/MM/yyyy"); }
        public static string UrlEditarReserva(object id) { return "~/EditarReserva.aspx?id=" + Numero(id); }
        public static string UrlEspacio(object id) { return "~/Disponibilidad.aspx?id=" + Numero(id); }
        public static string UrlEditarUsuario(object id) { return "~/UsuarioEdit.aspx?id=" + Numero(id); }
        public static string UrlEditarEspacio(object id) { return "~/EspacioEdit.aspx?id=" + Numero(id); }
    }
}