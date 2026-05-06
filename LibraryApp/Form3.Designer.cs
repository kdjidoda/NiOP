namespace LibraryApp
{
    partial class Form3
    {
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnObrisi;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnObrisi = new System.Windows.Forms.Button();

            dataGridView1.Top = 10; dataGridView1.Left = 10; dataGridView1.Width = 460; dataGridView1.Height = 200;

            btnObrisi.Text = "Obriši"; btnObrisi.Top = 220; btnObrisi.Left = 10;
            btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);

            this.Controls.Add(dataGridView1);
            this.Controls.Add(btnObrisi);

            this.Text = "Brisanje";
            this.ClientSize = new System.Drawing.Size(500, 260);
        }
    }
}
