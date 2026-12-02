using System;
using ReservasUTP.Controllers;
namespace ReservasUTP.Web {
 public partial class Confirmacion : WebBase {
  protected void Page_Load(object sender,EventArgs e){
   var r=Session["ConfirmacionReserva"] as ResultadoReserva;
   if(r==null || !r.Ok || r.Usuario.IdUsuario!=UsuarioActual.IdUsuario){Response.Redirect("~/MisReservas.aspx",true);return;}
   litDatos.Text="<table class='confirm-table'>"+
    F("N.º de reserva","#"+r.IdReserva)+F("Usuario",WebUtil.H(r.Usuario.Nombre)+" ("+WebUtil.H(r.Usuario.Rol)+")")+
    F("Espacio",WebUtil.H(r.Espacio.Nombre))+F("Categoría",WebUtil.H(r.Espacio.Categoria))+F("Fecha",r.Fecha.ToString("yyyy-MM-dd"))+
    F("Horario",WebUtil.Hora(r.HoraInicio)+" - "+WebUtil.Hora(r.HoraFin))+F("Estado","Activa")+"</table>";
   lblCorreo.Text=WebUtil.H(r.AvisoCorreo)+"<br/>Tiempo de procesamiento: "+r.TiempoMs.ToString("0.0")+" ms (RNF-01 &lt; 3000 ms)";
   lblCorreo.CssClass="confirm-notice"+(r.NotificacionEnviada?"":" alert-warn");
  }
  private static string F(string a,string b){return "<tr><td>"+WebUtil.H(a)+"</td><td>"+b+"</td></tr>";}
 }
}