using System;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
using ReservasUTP.Controllers;
namespace ReservasUTP.Web {
 public partial class AdminReservas : WebBase {
  protected void Page_Load(object sender,EventArgs e){RequiereAdmin();if(!IsPostBack){if(Request.QueryString["ok"]=="modificada")Aviso(lblAviso,"Reserva modificada correctamente.",true);Cargar();}}
  private void Cargar(){gvReservas.DataSource=Reserva.ObtenerTodas();gvReservas.DataBind();}
  protected void AccionFila(object sender,GridViewCommandEventArgs e){if(e.CommandName!="Cancelar")return;
   int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   try {var r=CtrlGestionReserva.Cancelar(id,UsuarioActual.IdUsuario,true,"Cancelada desde panel administrador.");Aviso(lblAviso,r.Ok?"Reserva cancelada.":r.Error,r.Ok);Cargar();}
   catch(Exception){Aviso(lblAviso,"No se pudo cancelar.");}
  }
 }
}