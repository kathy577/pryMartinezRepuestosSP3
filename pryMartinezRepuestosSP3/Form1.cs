namespace pryMartinezRepuestosSP3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int Contador = 0;
        Repuesto[] repuestos = new
        Repuesto[100];
        public string Marca;
        public string Origen;
        public int Numero;
        public string Descripcion;
        public float Precio;

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (Contador >= 100)
            {
                MessageBox.Show("Limite de 100 repuestos superado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (cmbMarca.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccionar Marca");
            }
            if (cmbOrigen.SelectedIndex == -1)
            { 
                MessageBox.Show("Seleccionar Origen", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            




        }

        private void Form1_Load(object sender, EventArgs e)
        {




        }
        public struct Repuesto
        {
            




        }
    }
 


}
