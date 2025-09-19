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

namespace Laboratorio04_3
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
            if (dpInicio.SelectedDate == null || dpFin.SelectedDate == null)
            {
                MessageBox.Show("Seleccione ambas fechas.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fechaInicio = dpInicio.SelectedDate.Value;
            DateTime fechaFin = dpFin.SelectedDate.Value;

            List<PedidoDetalle> lista = new List<PedidoDetalle>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarDetallesPedidosPorFecha", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PedidoDetalle detalle = new PedidoDetalle
                    {
                        IdPedido = Convert.ToInt32(dr["idPedido"]),
                        FechaPedido = Convert.ToDateTime(dr["FechaPedido"]),
                        IdProducto = Convert.ToInt32(dr["idProducto"]),
                        Cantidad = Convert.ToInt32(dr["cantidad"]),
                        PrecioUnidad = Convert.ToDecimal(dr["preciounidad"]),
                        Descuento = Convert.ToSingle(dr["descuento"])
                    };
                    lista.Add(detalle);
                }

                dr.Close();
            }

            dgDetalles.ItemsSource = lista;
        }
    }
    public class PedidoDetalle
    {
        public int IdPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnidad { get; set; }
        public float Descuento { get; set; }
    }

}