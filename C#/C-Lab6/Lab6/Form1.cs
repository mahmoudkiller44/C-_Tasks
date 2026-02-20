namespace Lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void companyNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormatDialogForm dlg = new FormatDialogForm();

            
            dlg.CurrentFont = txtCompany.Font;
            dlg.CurrentColor = txtCompany.ForeColor;
            dlg.CurrentText = txtCompany.Text;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                
                txtCompany.Font = dlg.SelectedFont;
                txtCompany.ForeColor = dlg.SelectedColor;
                txtCompany.Text = dlg.NewText;
            }
        }

        private void txtCompany_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
