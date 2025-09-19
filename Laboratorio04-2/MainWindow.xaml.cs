using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laboratorio04_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string conexion = "Server=LAB1502-015\\SQLEXPRESS;Database=NeptunoDBB2;User Id=jhuayra;Password=dayron123HP;Integrated Security=true;TrustServerCertificate=True;";


        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            List<Proveedor> lista = new List<Proveedor>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_obtenerProveedores", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombrecontacto", string.IsNullOrWhiteSpace(txtNombre.Text) ? (object)DBNull.Value : txtNombre.Text);
                cmd.Parameters.AddWithValue("@ciudad", string.IsNullOrWhiteSpace(txtCiudad.Text) ? (object)DBNull.Value : txtCiudad.Text);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Proveedor prov = new Proveedor
                    {
                        IdProveedor = Convert.ToInt32(dr["idProveedor"]),
                        NombreCompañia = dr["nombreCompañia"].ToString(),
                        NombreContacto = dr["nombrecontacto"].ToString(),
                        CargoContacto = dr["cargocontacto"].ToString(),
                        Direccion = dr["direccion"].ToString(),
                        Ciudad = dr["ciudad"].ToString(),
                        Region = dr["region"].ToString(),
                        CodPostal = dr["codPostal"].ToString(),
                        Pais = dr["pais"].ToString(),
                        Telefono = dr["telefono"].ToString(),
                        Fax = dr["fax"].ToString(),
                        PaginaPrincipal = dr["paginaprincipal"].ToString()
                    };
                    lista.Add(prov);
                }

                dr.Close();
            }

            dgProveedores.ItemsSource = lista;
        }
    }

    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        public string PaginaPrincipal { get; set; }
    }

}