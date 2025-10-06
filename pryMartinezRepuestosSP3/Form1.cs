namespace pryMartinezRepuestosSP3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int indice = 0;
        int vNumeroRepuestos = 0;  
        int vMarca = 0;
        int vOrigen = 0;    
        decimal vTotal = 0;
        string vDescripcion = "";
        string[] vectorRepuesto = new string[100];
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
            for (int i = 0; i < Contador; i++ + )
            {
                if repuestos[i].Numero == Numero)
            }
            {
                MessageBox.Show("Ya existe un repuesto con ese numero", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            repuestos[Contador].Marca = Marca;
            repuestos[Contador].Origen = Origen;
            repuestos[Contador].Descripcion = Descripcion;
            repuestos[Contador].Precio = Precio;
            Contador++;
            MessageBox("Repuesto guardado correctamente");







        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbMarca.Items.Add("(P)Peugeot");
            cmbMarca.Items.Add("(f) Fiat");
            cmbMarca.Items.Add("(R) Renault");
            cmbOrigen.Items.Add("Importado");
            cmbOrigen.Items.Add("Nacinal");
            



        }
        public struct Repuesto
        {





        }
       

    }
 


}
