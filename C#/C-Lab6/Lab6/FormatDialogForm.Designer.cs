namespace Lab6
{
    partial class FormatDialogForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            Font = new TabPage();
            rbCourier = new RadioButton();
            rbArial = new RadioButton();
            rbTimes = new RadioButton();
            Size = new TabPage();
            rb24 = new RadioButton();
            rb20 = new RadioButton();
            rb16 = new RadioButton();
            Color = new TabPage();
            btnColor = new Button();
            TextTab = new TabPage();
            txtNew = new TextBox();
            txtOld = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tabControl1.SuspendLayout();
            Font.SuspendLayout();
            Size.SuspendLayout();
            Color.SuspendLayout();
            TextTab.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Font);
            tabControl1.Controls.Add(Size);
            tabControl1.Controls.Add(Color);
            tabControl1.Controls.Add(TextTab);
            tabControl1.Dock = DockStyle.Top;
            tabControl1.Location = new Point(0, 0);
            tabControl1.MaximumSize = new Size(0, 220);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 220);
            tabControl1.TabIndex = 0;
            // 
            // Font
            // 
            Font.Controls.Add(label1);
            Font.Controls.Add(rbCourier);
            Font.Controls.Add(rbArial);
            Font.Controls.Add(rbTimes);
            Font.Location = new Point(4, 34);
            Font.Name = "Font";
            Font.Padding = new Padding(3);
            Font.Size = new Size(792, 182);
            Font.TabIndex = 0;
            Font.Text = "Font";
            Font.UseVisualStyleBackColor = true;
            Font.Click += Font_Click;
            // 
            // rbCourier
            // 
            rbCourier.AutoSize = true;
            rbCourier.Location = new Point(488, 133);
            rbCourier.Name = "rbCourier";
            rbCourier.Size = new Size(94, 29);
            rbCourier.TabIndex = 2;
            rbCourier.TabStop = true;
            rbCourier.Text = "Courier";
            rbCourier.UseVisualStyleBackColor = true;
            // 
            // rbArial
            // 
            rbArial.AutoSize = true;
            rbArial.Location = new Point(322, 133);
            rbArial.Name = "rbArial";
            rbArial.Size = new Size(72, 29);
            rbArial.TabIndex = 1;
            rbArial.TabStop = true;
            rbArial.Text = "Arial";
            rbArial.UseVisualStyleBackColor = true;
            // 
            // rbTimes
            // 
            rbTimes.AutoSize = true;
            rbTimes.Location = new Point(108, 133);
            rbTimes.Name = "rbTimes";
            rbTimes.Size = new Size(184, 29);
            rbTimes.TabIndex = 0;
            rbTimes.TabStop = true;
            rbTimes.Text = "Times New Roman";
            rbTimes.UseVisualStyleBackColor = true;
            rbTimes.CheckedChanged += rbTimes_CheckedChanged;
            // 
            // Size
            // 
            Size.Controls.Add(label2);
            Size.Controls.Add(rb24);
            Size.Controls.Add(rb20);
            Size.Controls.Add(rb16);
            Size.Location = new Point(4, 34);
            Size.Name = "Size";
            Size.Padding = new Padding(3);
            Size.Size = new Size(792, 182);
            Size.TabIndex = 1;
            Size.Text = "Size";
            Size.UseVisualStyleBackColor = true;
            Size.Click += Size_Click;
            // 
            // rb24
            // 
            rb24.AutoSize = true;
            rb24.Location = new Point(470, 131);
            rb24.Name = "rb24";
            rb24.Size = new Size(57, 29);
            rb24.TabIndex = 2;
            rb24.TabStop = true;
            rb24.Text = "24";
            rb24.UseVisualStyleBackColor = true;
            // 
            // rb20
            // 
            rb20.AutoSize = true;
            rb20.Location = new Point(335, 131);
            rb20.Name = "rb20";
            rb20.Size = new Size(57, 29);
            rb20.TabIndex = 1;
            rb20.TabStop = true;
            rb20.Text = "20";
            rb20.UseVisualStyleBackColor = true;
            // 
            // rb16
            // 
            rb16.AutoSize = true;
            rb16.Location = new Point(180, 131);
            rb16.Name = "rb16";
            rb16.Size = new Size(57, 29);
            rb16.TabIndex = 0;
            rb16.TabStop = true;
            rb16.Text = "16";
            rb16.UseVisualStyleBackColor = true;
            // 
            // Color
            // 
            Color.Controls.Add(btnColor);
            Color.Location = new Point(4, 34);
            Color.Name = "Color";
            Color.Padding = new Padding(3);
            Color.Size = new Size(792, 182);
            Color.TabIndex = 2;
            Color.Text = "Color";
            Color.UseVisualStyleBackColor = true;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(253, 70);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(238, 34);
            btnColor.TabIndex = 0;
            btnColor.Text = "Choose Color";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // TextTab
            // 
            TextTab.Controls.Add(label4);
            TextTab.Controls.Add(label3);
            TextTab.Controls.Add(txtNew);
            TextTab.Controls.Add(txtOld);
            TextTab.Location = new Point(4, 34);
            TextTab.Name = "TextTab";
            TextTab.Padding = new Padding(3);
            TextTab.Size = new Size(792, 182);
            TextTab.TabIndex = 3;
            TextTab.Text = "Text";
            TextTab.UseVisualStyleBackColor = true;
            // 
            // txtNew
            // 
            txtNew.Location = new Point(444, 68);
            txtNew.Name = "txtNew";
            txtNew.Size = new Size(245, 31);
            txtNew.TabIndex = 1;
            // 
            // txtOld
            // 
            txtOld.Location = new Point(106, 68);
            txtOld.Name = "txtOld";
            txtOld.ReadOnly = true;
            txtOld.Size = new Size(222, 31);
            txtOld.TabIndex = 0;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(184, 226);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(112, 34);
            btnOK.TabIndex = 1;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(474, 226);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 32);
            label1.Name = "label1";
            label1.Size = new Size(124, 25);
            label1.TabIndex = 3;
            label1.Text = "Choose Font:-";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 25);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 3;
            label2.Text = "FONT SIZE:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 25);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 2;
            label3.Text = "OLD Text:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(444, 25);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 3;
            label4.Text = "NEW Text:";
            // 
            // FormatDialogForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 266);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(tabControl1);
            Name = "FormatDialogForm";
            Text = "Format";
            tabControl1.ResumeLayout(false);
            Font.ResumeLayout(false);
            Font.PerformLayout();
            Size.ResumeLayout(false);
            Size.PerformLayout();
            Color.ResumeLayout(false);
            TextTab.ResumeLayout(false);
            TextTab.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Font;
        private TabPage Size;
        private TabPage Color;
        private TabPage TextTab;
        private RadioButton rbArial;
        private RadioButton rbTimes;
        private RadioButton rbCourier;
        private RadioButton rb24;
        private RadioButton rb20;
        private RadioButton rb16;
        private Button btnColor;
        private TextBox txtNew;
        private TextBox txtOld;
        private Button btnOK;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label3;
    }
}