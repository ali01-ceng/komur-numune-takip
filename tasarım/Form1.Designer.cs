namespace tasarım
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label2 = new Label();
            numericUpDown1 = new NumericUpDown();
            buttonguncelle = new Button();
            buttonkayit = new Button();
            partibitis = new DateTimePicker();
            partibaslangic = new DateTimePicker();
            gkmiktar = new TextBox();
            firma = new TextBox();
            partino = new TextBox();
            muhurno = new TextBox();
            numunealan = new TextBox();
            labelmuhurno = new Label();
            labelpartino = new Label();
            labelgkmiktar = new Label();
            labelnumunealan = new Label();
            labelpartibaslangic = new Label();
            labelpartibitis = new Label();
            labelfirma = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.BackColor = Color.FromArgb(204, 32, 48);
            label1.Font = new Font("Perpetua Titling MT", 36F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(314, 19);
            label1.Name = "label1";
            label1.Size = new Size(910, 80);
            label1.TabIndex = 4;
            label1.Text = "KÖMÜR NUMUNE KABUL";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(19, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(272, 94);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(204, 32, 48);
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(numericUpDown1);
            panel1.Controls.Add(buttonguncelle);
            panel1.Controls.Add(buttonkayit);
            panel1.Controls.Add(partibitis);
            panel1.Controls.Add(partibaslangic);
            panel1.Controls.Add(gkmiktar);
            panel1.Controls.Add(firma);
            panel1.Controls.Add(partino);
            panel1.Controls.Add(muhurno);
            panel1.Controls.Add(numunealan);
            panel1.Controls.Add(labelmuhurno);
            panel1.Controls.Add(labelpartino);
            panel1.Controls.Add(labelgkmiktar);
            panel1.Controls.Add(labelnumunealan);
            panel1.Controls.Add(labelpartibaslangic);
            panel1.Controls.Add(labelpartibitis);
            panel1.Controls.Add(labelfirma);
            panel1.Location = new Point(19, 125);
            panel1.Name = "panel1";
            panel1.Size = new Size(1258, 342);
            panel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(719, 174);
            label2.Name = "label2";
            label2.Size = new Size(309, 44);
            label2.TabIndex = 24;
            label2.Text = "BARKOD SAYISI:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            numericUpDown1.Location = new Point(1034, 177);
            numericUpDown1.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(105, 38);
            numericUpDown1.TabIndex = 23;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonguncelle
            // 
            buttonguncelle.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            buttonguncelle.ForeColor = Color.Black;
            buttonguncelle.Image = (Image)resources.GetObject("buttonguncelle.Image");
            buttonguncelle.ImageAlign = ContentAlignment.MiddleLeft;
            buttonguncelle.Location = new Point(1075, 243);
            buttonguncelle.Name = "buttonguncelle";
            buttonguncelle.Size = new Size(169, 55);
            buttonguncelle.TabIndex = 21;
            buttonguncelle.Text = "GÜNCELLE";
            buttonguncelle.TextAlign = ContentAlignment.MiddleRight;
            buttonguncelle.UseVisualStyleBackColor = true;
            buttonguncelle.Click += buttonguncelle_Click;
            // 
            // buttonkayit
            // 
            buttonkayit.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            buttonkayit.ForeColor = Color.Black;
            buttonkayit.Image = (Image)resources.GetObject("buttonkayit.Image");
            buttonkayit.ImageAlign = ContentAlignment.MiddleLeft;
            buttonkayit.Location = new Point(842, 243);
            buttonkayit.Name = "buttonkayit";
            buttonkayit.Size = new Size(169, 55);
            buttonkayit.TabIndex = 19;
            buttonkayit.Text = "KAYDET";
            buttonkayit.TextAlign = ContentAlignment.MiddleRight;
            buttonkayit.UseVisualStyleBackColor = true;
            buttonkayit.Click += button1_Click;
            // 
            // partibitis
            // 
            partibitis.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            partibitis.Format = DateTimePickerFormat.Short;
            partibitis.Location = new Point(1034, 69);
            partibitis.Name = "partibitis";
            partibitis.Size = new Size(210, 38);
            partibitis.TabIndex = 18;
            // 
            // partibaslangic
            // 
            partibaslangic.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            partibaslangic.Format = DateTimePickerFormat.Short;
            partibaslangic.Location = new Point(1034, 15);
            partibaslangic.Name = "partibaslangic";
            partibaslangic.Size = new Size(210, 38);
            partibaslangic.TabIndex = 16;
            // 
            // gkmiktar
            // 
            gkmiktar.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            gkmiktar.Location = new Point(334, 180);
            gkmiktar.Name = "gkmiktar";
            gkmiktar.Size = new Size(210, 38);
            gkmiktar.TabIndex = 15;
            // 
            // firma
            // 
            firma.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            firma.Location = new Point(334, 15);
            firma.Name = "firma";
            firma.Size = new Size(210, 38);
            firma.TabIndex = 14;
            // 
            // partino
            // 
            partino.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            partino.Location = new Point(334, 125);
            partino.Name = "partino";
            partino.Size = new Size(210, 38);
            partino.TabIndex = 13;
            // 
            // muhurno
            // 
            muhurno.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            muhurno.Location = new Point(1034, 123);
            muhurno.Name = "muhurno";
            muhurno.Size = new Size(210, 38);
            muhurno.TabIndex = 10;
            // 
            // numunealan
            // 
            numunealan.Font = new Font("Verdana", 15F, FontStyle.Regular, GraphicsUnit.Point);
            numunealan.Location = new Point(334, 70);
            numunealan.Name = "numunealan";
            numunealan.Size = new Size(210, 38);
            numunealan.TabIndex = 8;
            // 
            // labelmuhurno
            // 
            labelmuhurno.BackColor = Color.Transparent;
            labelmuhurno.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelmuhurno.Location = new Point(601, 120);
            labelmuhurno.Name = "labelmuhurno";
            labelmuhurno.Size = new Size(427, 44);
            labelmuhurno.TabIndex = 7;
            labelmuhurno.Text = "MÜHÜR NUMARALARI:";
            labelmuhurno.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelpartino
            // 
            labelpartino.BackColor = Color.Transparent;
            labelpartino.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelpartino.Location = new Point(74, 120);
            labelpartino.Name = "labelpartino";
            labelpartino.Size = new Size(254, 44);
            labelpartino.TabIndex = 5;
            labelpartino.Text = "PARTİ NO:";
            labelpartino.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelgkmiktar
            // 
            labelgkmiktar.BackColor = Color.Transparent;
            labelgkmiktar.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelgkmiktar.Location = new Point(49, 174);
            labelgkmiktar.Name = "labelgkmiktar";
            labelgkmiktar.Size = new Size(279, 44);
            labelgkmiktar.TabIndex = 4;
            labelgkmiktar.Text = "G\\K MİKTARI:";
            labelgkmiktar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelnumunealan
            // 
            labelnumunealan.BackColor = Color.Transparent;
            labelnumunealan.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelnumunealan.Location = new Point(-60, 66);
            labelnumunealan.Name = "labelnumunealan";
            labelnumunealan.Size = new Size(388, 44);
            labelnumunealan.TabIndex = 3;
            labelnumunealan.Text = "NUMUNEYİ ALAN:";
            labelnumunealan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelpartibaslangic
            // 
            labelpartibaslangic.BackColor = Color.Transparent;
            labelpartibaslangic.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelpartibaslangic.Location = new Point(550, 12);
            labelpartibaslangic.Name = "labelpartibaslangic";
            labelpartibaslangic.Size = new Size(478, 44);
            labelpartibaslangic.TabIndex = 2;
            labelpartibaslangic.Text = "PARTİ BAŞLANGIÇ TARİHİ:";
            labelpartibaslangic.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelpartibitis
            // 
            labelpartibitis.BackColor = Color.Transparent;
            labelpartibitis.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelpartibitis.Location = new Point(664, 66);
            labelpartibitis.Name = "labelpartibitis";
            labelpartibitis.Size = new Size(364, 44);
            labelpartibitis.TabIndex = 1;
            labelpartibitis.Text = "PARTİ BİTİŞ TARİHİ:";
            labelpartibitis.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelfirma
            // 
            labelfirma.BackColor = Color.Transparent;
            labelfirma.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            labelfirma.Location = new Point(90, 12);
            labelfirma.Name = "labelfirma";
            labelfirma.Size = new Size(238, 44);
            labelfirma.TabIndex = 0;
            labelfirma.Text = "FİRMA:";
            labelfirma.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.None;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Window;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.GridColor = SystemColors.ActiveCaptionText;
            dataGridView1.Location = new Point(19, 473);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(1258, 404);
            dataGridView1.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.WhiteSmoke;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1296, 889);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label labelfirma;
        private Label labelpartino;
        private Label labelgkmiktar;
        private Label labelnumunealan;
        private Label labelpartibaslangic;
        private Label labelpartibitis;
        private Label labelmuhurno;
        private TextBox numunealan;
        private TextBox gkmiktar;
        private TextBox firma;
        private TextBox partino;
        private TextBox muhurno;
        private DateTimePicker partibitis;
        private DateTimePicker partibaslangic;
        private Button buttonguncelle;
        private Button buttonkayit;
        private DataGridView dataGridView1;
        private Label label2;
        private NumericUpDown numericUpDown1;
    }
}
