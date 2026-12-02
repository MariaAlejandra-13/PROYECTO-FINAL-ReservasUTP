using System;
using System.IO;
using System.Web;
using System.Web.UI;
using ReservasUTP.Models;
namespace ReservasUTP.Web {
 public partial class SiteMaster : MasterPage {
  protected global::System.Web.UI.WebControls.Literal litNombre;
  protected global::System.Web.UI.WebControls.Literal litSeccion;
  protected void Page_Load(object sender,EventArgs e) {
   var page=Page as WebBase; var u=page==null?null:page.UsuarioActual;
   if(u!=null) litNombre.Text=HttpUtility.HtmlEncode(u.Nombre+"  ("+u.Rol+")");
   string p=Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath).ToLowerInvariant();
   string s="";
   switch(p){
    case "catalogo.aspx": s="Explorar espacios"; break;
    case "disponibilidad.aspx": s="Disponibilidad y Reserva"; break;
    case "confirmacion.aspx": s="Reserva confirmada"; break;
    case "misreservas.aspx": s="Mis reservas"; break;
    case "editarreserva.aspx": s="Modificar reserva"; break;
    case "adminusuarios.aspx": case "adminespacios.aspx": case "adminreservas.aspx": s="Panel administrativo"; break;
    case "usuarioedit.aspx": s="Administración de usuarios"; break;
    case "espacioedit.aspx": s="Administración de espacios"; break;
    default: s="Reservas"; break;
   }
   litSeccion.Text=HttpUtility.HtmlEncode(s);
  }
 }
}