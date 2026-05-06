namespace LibraryApp
{
    partial class Form2
    {
        private System.Windows.Forms.DataGridView dataGridView1;

        private void InitializeComponent()
        {
            dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGridView1.Location = new System.Drawing.Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new System.Drawing.Size(500, 300);
            dataGridView1.TabIndex = 0;
            // 
            // Form2
            // 
            ClientSize = new System.Drawing.Size(500, 300);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Pregled";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }
    }
}
