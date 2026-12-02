using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using ReservasUTP.Config;
using ReservasUTP.Models;
using ReservasUTP.Controllers;
namespace ReservasUTP.Web {
 public partial class Disponibilidad : WebBase {
  protected void Page_Load(object sender,EventArgs e) {
   if(!IsPostBack){
    var all=Espacio.ObtenerTodos(); ddlEspacio.DataTextField="Text";ddlEspacio.DataValueField="Value";ddlEspacio.DataSource=all.Select(x=>new ListItem(x.Nombre+" — "+x.Categoria,x.IdEspacio.ToString())).ToList();ddlEspacio.DataBind();
    int id=IdQuery("id");if(id>0 && ddlEspacio.Items.FindByValue(id.ToString())!=null) ddlEspacio.SelectedValue=id.ToString();
    DateTime fd;if(!DateTime.TryParse(Request.QueryString["fecha"],out fd)) fd=new DateTime(2026,10,19);
    txtFecha.Text=WebUtil.Fecha(fd);txtReservarFecha.Text=WebUtil.Fecha(fd);
    var enabled=Espacio.ObtenerHabilitados();ddlReservarEspacio.DataTextField="Text";ddlReservarEspacio.DataValueField="Value";ddlReservarEspacio.DataSource=enabled.Select(x=>new ListItem(x.Nombre+" ("+x.Categoria+")",x.IdEspacio.ToString())).ToList();ddlReservarEspacio.DataBind();
    if(ddlReservarEspacio.Items.FindByValue(ddlEspacio.SelectedValue)!=null)ddlReservarEspacio.SelectedValue=ddlEspacio.SelectedValue;
    foreach(var b in AppConfig.BloquesHorarios){ddlInicio.Items.Add(new ListItem(WebUtil.Hora(b.Inicio),WebUtil.Hora(b.Inicio)));ddlFin.Items.Add(new ListItem(WebUtil.Hora(b.Fin),WebUtil.Hora(b.Fin)));}
    ddlInicio.SelectedValue="12:00";ddlFin.SelectedValue="13:00";
    if(ddlReservarEspacio.Items.Count==0){Aviso(lblError,"No hay espacios habilitados.");pnlDetalle.Visible=false;return;}
    string hi=Request.QueryString["hi"]; string hf=Request.QueryString["hf"];
    if(hi!=null && ddlInicio.Items.FindByValue(hi)!=null)ddlInicio.SelectedValue=hi;
    if(hf!=null && ddlFin.Items.FindByValue(hf)!=null)ddlFin.SelectedValue=hf;
    if(Request.QueryString["fecha"]!=null)txtReservarFecha.Text=txtFecha.Text;
    Renderizar(false);
   }
  }
  protected void CambiarEspacio(object sender,EventArgs e) {ddlVista.SelectedValue="diaria"; Renderizar(false);}
  protected void Consultar_Click(object sender,EventArgs e){Renderizar(chkFalloBD.Checked);}
  private void Renderizar(bool falla){
   try {
    lblError.Visible=false;
    if(ddlEspacio.SelectedIndex<0)return;
    int id=int.Parse(ddlEspacio.SelectedValue); DateTime fecha;
    if(!DateTime.TryParse(txtFecha.Text,out fecha)) {Aviso(lblError,"Fecha no válida.");return;}
    var espacio=Espacio.ObtenerPorId(id);
    if(espacio!=null){pnlDetalle.Visible=true;imgEspacio.ImageUrl=WebUtil.UrlImagen(espacio.Imagen);litNombre.Text=WebUtil.H(espacio.Nombre);litCategoria.Text=WebUtil.H(espacio.Categoria);litUbicacion.Text=WebUtil.H(espacio.Ubicacion);litCapacidad.Text="Capacidad: "+espacio.Capacidad;litTamano.Text="Tamaño: "+espacio.TamanoM2.ToString("0.#")+" m²";litWifi.Text="Wi-Fi: "+(espacio.Wifi?"Sí":"No");litEnchufes.Text="Enchufes: "+(espacio.Enchufes?"Sí":"No");litAC.Text="A/C: "+(espacio.AireAcondicionado?"Sí":"No");litDescripcion.Text=WebUtil.H(espacio.Descripcion);litEquipo.Text=WebUtil.H(espacio.Equipamiento);}
    var res=CtrlConsultarHorario.ConsultarDisponibilidad(id,fecha,ddlVista.SelectedValue,falla);
    if(!res.Ok){litMatriz.Text=""; Aviso(lblError,res.Error);return;}
    if(ddlReservarEspacio.Items.FindByValue(id.ToString())!=null)ddlReservarEspacio.SelectedValue=id.ToString();
    txtReservarFecha.Text=WebUtil.Fecha(fecha);
    var b=new StringBuilder("<table class='data'><thead><tr><th>Bloque horario</th>");
    foreach(string col in res.Columnas)b.Append("<th>").Append(WebUtil.H(col)).Append("</th>");b.Append("</tr></thead><tbody>");
    foreach(var fila in res.Matriz){b.Append("<tr><th>").Append(WebUtil.H(fila.Bloque)).Append("</th>");
     foreach(var cel in fila.Celdas){if(cel.Ocupado) b.Append("<td class='occupied'>Ocupado</td>");else {
      string url="Disponibilidad.aspx?id="+id+"&fecha="+HttpUtility.UrlEncode(WebUtil.Fecha(cel.Fecha))+"&hi="+HttpUtility.UrlEncode(WebUtil.Hora(fila.HoraInicio))+"&hf="+HttpUtility.UrlEncode(WebUtil.Hora(fila.HoraFin));
      if(ddlReservarEspacio.Items.FindByValue(cel.IdEspacio.ToString())!=null && cel.IdEspacio!=id) url="Disponibilidad.aspx?id="+cel.IdEspacio+"&fecha="+HttpUtility.UrlEncode(WebUtil.Fecha(cel.Fecha))+"&hi="+HttpUtility.UrlEncode(WebUtil.Hora(fila.HoraInicio))+"&hf="+HttpUtility.UrlEncode(WebUtil.Hora(fila.HoraFin));
      b.Append("<td class='available'><a href='").Append(HttpUtility.HtmlAttributeEncode(url)).Append("'>Disponible</a></td>");
     }}b.Append("</tr>");}b.Append("</tbody></table>");litMatriz.Text=b.ToString();
   }catch(Exception) {Aviso(lblError,"No fue posible actualizar disponibilidad.");}
  }
  protected void Reservar_Click(object sender,EventArgs e){
   try {
    int id;DateTime fecha;TimeSpan hi,hf;
    if(!int.TryParse(ddlReservarEspacio.SelectedValue,out id)||!DateTime.TryParse(txtReservarFecha.Text,out fecha)||!TimeSpan.TryParse(ddlInicio.SelectedValue,out hi)||!TimeSpan.TryParse(ddlFin.SelectedValue,out hf)) {Aviso(lblError,"Selecciona un espacio, fecha y horas válidas.");return;}
    var r=CtrlCrearReserva.ProcesarReserva(UsuarioActual.IdUsuario,id,fecha,hi,hf,chkFalloCorreo.Checked);
    if(!r.Ok){Aviso(lblError,r.Error);return;}
    Session["ConfirmacionReserva"]=r;
    Response.Redirect("~/Confirmacion.aspx",false);Context.ApplicationInstance.CompleteRequest();
   }catch(Exception){Aviso(lblError,"No se pudo realizar la reserva. Verifica los datos y la conexión.");}
  }
 }
}