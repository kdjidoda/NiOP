namespace LibraryApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtGodina;
        private System.Windows.Forms.Button btnSpremi;
        private System.Windows.Forms.Button btnPregled;
        private System.Windows.Forms.Button btnBrisanje;

        private void InitializeComponent()
        {
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtGodina = new System.Windows.Forms.TextBox();
            this.btnSpremi = new System.Windows.Forms.Button();
            this.btnPregled = new System.Windows.Forms.Button();
            this.btnBrisanje = new System.Windows.Forms.Button();

            this.SuspendLayout();

            txtNaziv.Top = 20; txtNaziv.Left = 20; txtNaziv.Width = 200; txtNaziv.PlaceholderText="Naziv";
            txtAutor.Top = 60; txtAutor.Left = 20; txtAutor.Width = 200; txtAutor.PlaceholderText="Autor";
            txtGodina.Top = 100; txtGodina.Left = 20; txtGodina.Width = 200; txtGodina.PlaceholderText="Godina";

            btnSpremi.Text = "Spremi"; btnSpremi.Top = 140; btnSpremi.Left = 20;
            btnPregled.Text = "Pregled"; btnPregled.Top = 180; btnPregled.Left = 20;
            btnBrisanje.Text = "Brisanje"; btnBrisanje.Top = 220; btnBrisanje.Left = 20;

            btnSpremi.Click += new System.EventHandler(this.btnSpremi_Click);
            btnPregled.Click += new System.EventHandler(this.btnPregled_Click);
            btnBrisanje.Click += new System.EventHandler(this.btnBrisanje_Click);

            this.Controls.Add(txtNaziv);
            this.Controls.Add(txtAutor);
            this.Controls.Add(txtGodina);
            this.Controls.Add(btnSpremi);
            this.Controls.Add(btnPregled);
            this.Controls.Add(btnBrisanje);

            this.Text = "Unos knjige";
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.ResumeLayout(false);
        }
    }
}
