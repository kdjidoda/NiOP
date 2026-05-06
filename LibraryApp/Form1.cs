using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        public BindingList<Knjiga> Knjige = new BindingList<Knjiga>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            Knjiga knjiga = new Knjiga(
                txtNaziv.Text,
                txtAutor.Text,
                int.Parse(txtGodina.Text)
            );

            MessageBox.Show("Spremljeno!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnPregled_Click(object sender, EventArgs e)
        {
            new Form2().Show();
        }

        private void btnBrisanje_Click(object sender, EventArgs e)
        {
            new Form3().Show();
        }
    }
}
