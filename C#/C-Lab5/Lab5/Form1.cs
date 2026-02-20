using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab5
{
    public partial class Form1 : Form
    {

        int[] years =
        {
            1988, 1989, 1990, 1991, 1992,
            1993, 1994, 1995, 1996, 1997
        };

        int[] revenue =
        {
            150, 170, 180, 175, 200,
            250, 210, 240, 280, 140
        };


        Label lblCompany;
        Label lblTitle;

        DataGridView dataGrid;
        Panel chartPanel;

        // Line color (default Blue)
        Color lineColor = Color.Blue;

        PointF[] savedPoints;

        public Form1()
        {
            InitializeComponent();

            CreateUI();
            LoadTable();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void CreateUI()
        {
            this.Text = "ABC Company";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            lblCompany = new Label();
            lblCompany.Text = "ABC Company";
            lblCompany.Font = new Font("Arial", 20, FontStyle.Bold);
            lblCompany.Dock = DockStyle.Top;
            lblCompany.Height = 50;
            lblCompany.TextAlign = ContentAlignment.MiddleCenter;

            lblTitle = new Label();
            lblTitle.Text = "Annual Revenue";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Italic);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 35;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            chartPanel = new Panel();
            chartPanel.Dock = DockStyle.Left;
            chartPanel.Width = 500;
            chartPanel.BackColor = Color.White;

            chartPanel.Paint += ChartPanel_Paint;
            chartPanel.MouseClick += ChartPanel_MouseClick;

            dataGrid = new DataGridView();
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.ReadOnly = true;
            dataGrid.AllowUserToAddRows = false;
            dataGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(dataGrid);
            this.Controls.Add(chartPanel);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblCompany);
        }


        private void LoadTable()
        {
            dataGrid.Columns.Add("Year", "Year");
            dataGrid.Columns.Add("Revenue", "Revenue");

            for (int i = 0; i < years.Length; i++)
            {
                dataGrid.Rows.Add(years[i], revenue[i]);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.R)
            {
                lineColor = Color.Red;
                chartPanel.Invalidate();
            }

            if (e.Control && e.KeyCode == Keys.G)
            {
                lineColor = Color.Green;
                chartPanel.Invalidate();
            }

            if (e.Control && e.KeyCode == Keys.B)
            {
                lineColor = Color.Blue;
                chartPanel.Invalidate();
            }
        }


        private void ChartPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (savedPoints == null)
                return;

            if (e.Button != MouseButtons.Left)
                return;

            float minDistance = 15; 
            int index = -1;

            for (int i = 0; i < savedPoints.Length; i++)
            {
                float dx = e.X - savedPoints[i].X;
                float dy = e.Y - savedPoints[i].Y;

                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    index = i;
                }
            }

            if (index != -1)
            {
                MessageBox.Show(
                    "Year: " + years[index] +
                    "\nRevenue: " + revenue[index],
                    "Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padding = 50;

            int width = chartPanel.Width - padding * 2;
            int height = chartPanel.Height - padding * 2;

            int originX = padding;
            int originY = chartPanel.Height - padding;

            int max = 0;
            foreach (int v in revenue)
            {
                if (v > max)
                    max = v;
            }

            // Axes
            Pen axisPen = new Pen(Color.Black, 2);

            g.DrawLine(axisPen,
                originX, originY,
                originX + width, originY);

            g.DrawLine(axisPen,
                originX, originY,
                originX, originY - height);

            Font font = new Font("Arial", 9);

            // Titles
            g.DrawString("Year", font, Brushes.Black,
                originX + width / 2, originY + 25);

            g.DrawString("Revenue", font, Brushes.Black,
                5, originY - height / 2);

            // Scale
            float scaleY = (float)height / max;

            int count = years.Length;

            float barWidth = width / (count * 1.5f);
            float gap = barWidth / 2;

            savedPoints = new PointF[count];

            // Bar Brush
            HatchBrush barBrush =
                new HatchBrush(
                    HatchStyle.ForwardDiagonal,
                    Color.Red,
                    Color.Transparent);

            // Bars
            for (int i = 0; i < count; i++)
            {
                float x = originX + gap + i * (barWidth + gap);

                float barHeight = revenue[i] * scaleY;

                float y = originY - barHeight;

                RectangleF bar = new RectangleF(
                    x, y, barWidth, barHeight);

                g.FillRectangle(barBrush, bar);

                g.DrawRectangle(Pens.Black,
                    x, y, barWidth, barHeight);

                // Year label
                g.DrawString(years[i].ToString(),
                    font,
                    Brushes.Black,
                    x - 5,
                    originY + 5);


                savedPoints[i] =
                    new PointF(x + barWidth / 2, y);
            }


            Pen linePen = new Pen(lineColor, 3);

            g.DrawLines(linePen, savedPoints);


            foreach (PointF p in savedPoints)
            {
                g.FillEllipse(
                    new SolidBrush(lineColor),
                    p.X - 4,
                    p.Y - 4,
                    8, 8);
            }
        }
    }
}