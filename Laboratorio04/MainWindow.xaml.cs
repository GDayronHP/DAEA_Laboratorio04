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
using Microsoft.Data.SqlClient;

namespace Laboratorio04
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
            CargarProductos();
        }

        private void CargarProductos()
        {
            List<Producto> lista = new List<Producto>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("usp_productos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Producto p = new Producto
                    {
                        IdProducto = Convert.ToInt32(dr["idProducto"]),
                        NombreProducto = dr["nombreProducto"].ToString(),
                        PrecioUnidad = Convert.ToDecimal(dr["precioUnidad"]),
                        Stock = Convert.ToInt32(dr["unidadesEnExistencia"])
                    };
                    lista.Add(p);
                }

                dr.Close();
            }

            dgProductos.ItemsSource = lista;
        }
    }

    public class Producto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioUnidad { get; set; }
        public int Stock { get; set; }
    }
}