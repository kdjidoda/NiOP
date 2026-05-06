using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            dataGridView1.DataSource = Program.lista.Knjige;
        }

        private void btnObrisi_Click(object sender, System.EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Program.lista.Knjige.RemoveAt(dataGridView1.CurrentRow.Index);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Program.lista.Knjige;
            }
        }
    }
}
