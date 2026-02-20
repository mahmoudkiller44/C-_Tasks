using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab6
{

    public partial class FormatDialogForm : Form
    {
        public string CurrentText;
        public string NewText;
        public Font CurrentFont;
        public Color CurrentColor;

        public Font SelectedFont;
        public Color SelectedColor;
        public FormatDialogForm()
        {
            InitializeComponent();
            Load += FormatDialogForm_Load;
        }
        private void FormatDialogForm_Load(object sender, EventArgs e)
        {

            if (CurrentFont.Name.Contains("Times"))
                rbTimes.Checked = true;
            else if (CurrentFont.Name.Contains("Arial"))
                rbArial.Checked = true;
            else
                rbCourier.Checked = true;


            if (CurrentFont.Size == 16)
                rb16.Checked = true;
            else if (CurrentFont.Size == 20)
                rb20.Checked = true;
            else
                rb24.Checked = true;


            SelectedColor = CurrentColor;


            txtOld.Text = CurrentText;
            txtNew.Text = CurrentText;
        }
        private void Size_Click(object sender, EventArgs e)
        {

        }

        private void Font_Click(object sender, EventArgs e)
        {

        }

        private void rbTimes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = SelectedColor;

            if (cd.ShowDialog() == DialogResult.OK)
            {
                SelectedColor = cd.Color;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            string fontName = "Times New Roman";

            if (rbArial.Checked)
                fontName = "Arial";

            if (rbCourier.Checked)
                fontName = "Courier New";


            float size = 16;

            if (rb20.Checked)
                size = 20;

            if (rb24.Checked)
                size = 24;


            SelectedFont = new Font(fontName, size);


            NewText = txtNew.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
