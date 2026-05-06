using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            dataGridView1.DataSource = Program.lista.Knjige;
        }

        private void Form2_Load(object sender, System.EventArgs e)
        {

        }
    }
}
