using System;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
using ReservasUTP.Controllers;
namespace ReservasUTP.Web {
 public partial class MisReservas : WebBase {
  protected void Page_Load(object sender,EventArgs e){if(!IsPostBack) Cargar();}
  private void Cargar(){gvReservas.DataSource=Reserva.ObtenerMisReservas(UsuarioActual.IdUsuario);gvReservas.DataBind();}
  protected void AccionFila(object sender,GridViewCommandEventArgs e){
   if(e.CommandName!="Cancelar")return;
   int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   try {var r=CtrlGestionReserva.Cancelar(id,UsuarioActual.IdUsuario,EsAdmin,"Cancelada por el usuario desde la web.");Aviso(lblAviso,r.Ok?"Reserva cancelada. El horario ha quedado libre.":r.Error,r.Ok);Cargar();}
   catch(Exception){Aviso(lblAviso,"No se pudo cancelar la reserva.");}
  }
 }
}