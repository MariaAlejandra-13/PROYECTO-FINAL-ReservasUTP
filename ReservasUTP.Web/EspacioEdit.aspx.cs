using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
using ReservasUTP.Config;
namespace ReservasUTP.Web {
 public partial class EspacioEdit : WebBase {
  private int Id {get{return IdQuery("id");}}
  protected void Page_Load(object sender,EventArgs e){RequiereAdmin();if(!IsPostBack){
    litTitulo.Text=Id>0?"Modificar espacio":"Registrar espacio";
    foreach(var cat in new[]{AppConfig.CatBiblioteca,AppConfig.CatTesis,AppConfig.CatAulas,AppConfig.CatGimnasio,AppConfig.CatMusica,AppConfig.CatAuditorios}.Concat(Espacio.ObtenerTodos().Select(x=>x.Categoria)).Distinct())ddlCategoria.Items.Add(new ListItem(cat));
    if(Id>0){var es=Espacio.ObtenerPorId(Id);if(es==null){Response.Redirect("~/AdminEspacios.aspx",true);return;}
      txtNombre.Text=es.Nombre;ddlCategoria.SelectedValue=es.Categoria;txtCapacidad.Text=es.Capacidad.ToString();txtTamano.Text=es.TamanoM2.ToString(System.Globalization.CultureInfo.InvariantCulture);
      txtUbicacion.Text=es.Ubicacion;ddlEstado.SelectedValue=es.Estado;txtDescripcion.Text=es.Descripcion;txtEquipo.Text=es.Equipamiento;
      chkWifi.Checked=es.Wifi;chkEnchufes.Checked=es.Enchufes;chkAC.Checked=es.AireAcondicionado;imgActual.ImageUrl=WebUtil.UrlImagen(es.Imagen);
    }
  }}
  protected void Guardar_Click(object sender,EventArgs e){
   int capacidad;decimal tamano;
   if(string.IsNullOrWhiteSpace(txtNombre.Text)||!int.TryParse(txtCapacidad.Text,out capacidad)||capacidad<=0 || !decimal.TryParse(txtTamano.Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out tamano)||tamano<0 || tamano>999999){Aviso(lblAviso,"Completa nombre, capacidad positiva y tamaño válido (usa punto para decimales).");return;}
   try{
    var espacio=Id>0?Espacio.ObtenerPorId(Id):new Espacio();if(espacio==null) return;
    espacio.Nombre=txtNombre.Text.Trim();espacio.Categoria=ddlCategoria.SelectedValue;espacio.Capacidad=capacidad;espacio.TamanoM2=tamano;espacio.Ubicacion=txtUbicacion.Text.Trim();espacio.Estado=ddlEstado.SelectedValue;
    espacio.Descripcion=txtDescripcion.Text.Trim();espacio.Equipamiento=txtEquipo.Text.Trim();espacio.Wifi=chkWifi.Checked;espacio.Enchufes=chkEnchufes.Checked;espacio.AireAcondicionado=chkAC.Checked;
    if(upImagen.HasFile){
      var ext=Path.GetExtension(upImagen.FileName).ToLowerInvariant();
      if(ext!=".jpg"&&ext!=".jpeg"&&ext!=".png"){Aviso(lblAviso,"Solo se permiten imágenes JPG y PNG.");return;}
      if(upImagen.PostedFile.ContentLength>5*1024*1024){Aviso(lblAviso,"La foto supera 5 MB.");return;}
      // Verifica que los bytes correspondan realmente a PNG o JPEG
      var stream=upImagen.PostedFile.InputStream; byte[] head=new byte[8]; int n=stream.Read(head,0,8);stream.Position=0;
      bool png=n>=8 && head[0]==137 && head[1]==80 && head[2]==78 && head[3]==71;
      bool jpg=n>=3 && head[0]==255 && head[1]==216 && head[2]==255;
      if(!png&&!jpg){Aviso(lblAviso,"La foto no tiene un formato de imagen válido.");return;}
      string fn="foto_"+Guid.NewGuid().ToString("N")+ext;
      string dir=Server.MapPath("~/Images/Uploads");Directory.CreateDirectory(dir);
      upImagen.SaveAs(Path.Combine(dir,fn));espacio.Imagen="Images/Uploads/"+fn;
    }
    if(Id>0) Espacio.Actualizar(espacio);else Espacio.Crear(espacio);
    Response.Redirect("~/AdminEspacios.aspx",false);Context.ApplicationInstance.CompleteRequest();
   }catch(Exception){Aviso(lblAviso,"No se pudo guardar. Comprueba los datos y los permisos de la carpeta Images/Uploads.");}
  }
 }
}