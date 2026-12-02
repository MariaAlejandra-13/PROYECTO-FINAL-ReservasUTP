using System;
using System.Linq;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
using ReservasUTP.Controllers;
using ReservasUTP.Config;
namespace ReservasUTP.Web {
 public partial class EditarReserva : WebBase {
  private int Id {get{return IdQuery("id");}}
  protected void Page_Load(object sender,EventArgs e){
   var r=Reserva.ObtenerPorId(Id);
   if(r==null || (!EsAdmin && r.IdUsuario!=UsuarioActual.IdUsuario)){Response.Redirect("~/MisReservas.aspx",true);return;}
   if(!IsPostBack){
    litReserva.Text="<p><b>Reserva #"+r.IdReserva+"</b> · "+WebUtil.H(r.UsuarioNombre)+" · Estado: "+WebUtil.H(r.Estado)+"</p>";
    btnGuardar.Enabled=r.Estado=="Activa";
    ddlEspacio.DataTextField="Text";ddlEspacio.DataValueField="Value";ddlEspacio.DataSource=Espacio.ObtenerHabilitados().Select(x=>new ListItem(x.Nombre,x.IdEspacio.ToString())).ToList();ddlEspacio.DataBind();
    if(ddlEspacio.Items.FindByValue(r.IdEspacio.ToString())!=null)ddlEspacio.SelectedValue=r.IdEspacio.ToString();
    txtFecha.Text=WebUtil.Fecha(r.Fecha);
    foreach(var b in AppConfig.BloquesHorarios){ddlInicio.Items.Add(new ListItem(WebUtil.Hora(b.Inicio)));ddlFin.Items.Add(new ListItem(WebUtil.Hora(b.Fin)));}
    if(ddlInicio.Items.FindByValue(WebUtil.Hora(r.HoraInicio))!=null)ddlInicio.SelectedValue=WebUtil.Hora(r.HoraInicio);
    if(ddlFin.Items.FindByValue(WebUtil.Hora(r.HoraFin))!=null)ddlFin.SelectedValue=WebUtil.Hora(r.HoraFin);
    txtObs.Text=r.Observacion;
   }
  }
  protected void Guardar_Click(object sender,EventArgs e){
   DateTime f;TimeSpan hi,hf;int esp;
   if(!DateTime.TryParse(txtFecha.Text,out f)||!TimeSpan.TryParse(ddlInicio.SelectedValue,out hi)||!TimeSpan.TryParse(ddlFin.SelectedValue,out hf)||!int.TryParse(ddlEspacio.SelectedValue,out esp)){Aviso(lblAviso,"Complete correctamente todos los campos.");return;}
   try {var r=CtrlGestionReserva.Modificar(Id,UsuarioActual.IdUsuario,esp,f,hi,hf,txtObs.Text,EsAdmin);
    if(!r.Ok){Aviso(lblAviso,r.Error);return;}
    Response.Redirect(EsAdmin?"~/AdminReservas.aspx?ok=modificada":"~/MisReservas.aspx?ok=modificada",false);Context.ApplicationInstance.CompleteRequest();
   }catch(Exception){Aviso(lblAviso,"No se pudo modificar la reserva.");}
  }
 }
}