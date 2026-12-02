using System;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
namespace ReservasUTP.Web {
 public partial class AdminEspacios : WebBase {
  protected void Page_Load(object sender,EventArgs e){RequiereAdmin();if(!IsPostBack)Cargar();}
  private void Cargar(){gvEspacios.DataSource=Espacio.ObtenerTodos();gvEspacios.DataBind();}
  protected void AccionFila(object sender,GridViewCommandEventArgs e){if(e.CommandName!="CambiarEstado")return;
   int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   try{var esp=Espacio.ObtenerPorId(id);if(esp==null)return;Espacio.CambiarEstado(id,esp.Estado=="Habilitado"?"Inhabilitado":"Habilitado");Aviso(lblAviso,"Estado actualizado en SQL Server.",true);Cargar();}
   catch(Exception){Aviso(lblAviso,"No se pudo actualizar el espacio.");}
  }
 }
}