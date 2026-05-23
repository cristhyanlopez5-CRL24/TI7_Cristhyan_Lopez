using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;


namespace Uso_De_APY
{
    public partial class Form1 : Form
    {
        private string apiKey = "6503a41b63d242c28c8c2a983d3877b4";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DGVDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVDatos.ReadOnly = true;
            DGVDatos.AllowUserToAddRows = false;
            DGVDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            cmbIdioma.Items.Add("Español");
            cmbIdioma.Items.Add("Inglés");
            cmbIdioma.SelectedIndex = 0;

            cmbOrden.Items.Add("Fecha");
            cmbOrden.Items.Add("Popularidad");
            cmbOrden.Items.Add("Relevancia");
            cmbOrden.SelectedIndex = 0;
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            if (txtBusqueda.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese una palabra clave para buscar noticias.");
                txtBusqueda.Focus();
                return;
            }

            await ConsultarNoticias();
        }

        private async Task ConsultarNoticias()
        {
            try
            {
               
                btnConsultar.Enabled = false;

                string busqueda = txtBusqueda.Text.Trim();
                string idioma = ObtenerIdioma();
                string orden = ObtenerOrden();

                string url = "https://newsapi.org/v2/everything?q=" + Uri.EscapeDataString(busqueda) +
                             "&language=" + idioma +
                             "&sortBy=" + orden +
                             "&pageSize=20" +
                             "&apiKey=" + apiKey;

                using (HttpClient cliente = new HttpClient())
                {
                    cliente.DefaultRequestHeaders.Add("User-Agent", "AplicacionNoticiasCSharp");

                    HttpResponseMessage respuesta = await cliente.GetAsync(url);

                    if (!respuesta.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Error al consultar la API. Código: " + respuesta.StatusCode);
                       
                        return;
                    }

                    string json = await respuesta.Content.ReadAsStringAsync();

                    JSON datos = JsonConvert.DeserializeObject<JSON>(json);

                    if (datos.status == "error")
                    {
                        MessageBox.Show("Error de la API: " + datos.message);
                        
                        return;
                    }

                    if (datos.articles == null || datos.articles.Count == 0)
                    {
                        MessageBox.Show("No se encontraron noticias con esa búsqueda.");
                        DGVDatos.DataSource = null;
                        
                        return;
                    }

                    List<Noticia> listaNoticias = new List<Noticia>();

                    foreach (Article articulo in datos.articles)
                    {
                        Noticia noticia = new Noticia();

                        noticia.Titulo = articulo.title;
                        noticia.Fuente = articulo.source != null ? articulo.source.name : "Sin fuente";
                        noticia.Autor = articulo.author;
                        noticia.FechaPublicacion = articulo.publishedAt;
                        noticia.Descripcion = articulo.description;
                        noticia.Url = articulo.url;

                        listaNoticias.Add(noticia);
                    }

                    DGVDatos.DataSource = listaNoticias;

                    
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("No se pudo conectar con la API. Verifique su conexión a Internet.");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
                
            }
            finally
            {
                btnConsultar.Enabled = true;
            }
        }

        private string ObtenerIdioma()
        {
            if (cmbIdioma.Text == "Español")
            {
                return "es";
            }
            else
            {
                return "en";
            }
        }

        private string ObtenerOrden()
        {
            if (cmbOrden.Text == "Fecha")
            {
                return "publishedAt";
            }
            else if (cmbOrden.Text == "Popularidad")
            {
                return "popularity";
            }
            else
            {
                return "relevancy";
            }
        }
    }
}
