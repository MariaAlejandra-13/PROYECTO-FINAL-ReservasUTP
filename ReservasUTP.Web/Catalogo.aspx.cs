using System;
using System.Linq;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
namespace ReservasUTP.Web {
 public partial class Catalogo : WebBase {
  protected void Page_Load(object sender,EventArgs e) { phAdminLocal.Visible=EsAdmin; if(!IsPostBack){ CargarCategorias(); Cargar(); } }
  private void CargarCategorias() { ddlCategoria.Items.Clear();ddlCategoria.Items.Add(new ListItem("Todas las categorías",""));foreach(var c in Espacio.ObtenerHabilitados().Select(x=>x.Categoria).Distinct().OrderBy(x=>x)) ddlCategoria.Items.Add(new ListItem(c,c)); }
  private void Cargar() {try {var items=Espacio.ObtenerHabilitados();string texto=txtBuscar.Text.Trim();string cat=ddlCategoria.SelectedValue;
    if(texto.Length>0) items=items.Where(e=>(e.Nombre??"").IndexOf(texto,StringComparison.OrdinalIgnoreCase)>=0||(e.Equipamiento??"").IndexOf(texto,StringComparison.OrdinalIgnoreCase)>=0||(e.Ubicacion??"").IndexOf(texto,StringComparison.OrdinalIgnoreCase)>=0).ToList();
    if(cat.Length>0) items=items.Where(e=>e.Categoria==cat).ToList();repEspacios.DataSource=items;repEspacios.DataBind();litTotal.Text=items.Count.ToString(); }
   catch(Exception) {Aviso(lblError,"No se pudo consultar el catálogo de espacios.");} }
  protected void Filtrar_Click(object sender,EventArgs e){Cargar();}
  protected void Limpiar_Click(object sender,EventArgs e){txtBuscar.Text="";ddlCategoria.SelectedIndex=0;Cargar();}
  protected void Salir_Click(object sender,EventArgs e){Session.Clear();Session.Abandon();Response.Redirect("~/Login.aspx",true);}
 }
}