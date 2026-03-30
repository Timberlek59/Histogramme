namespace Histogramme
{
    partial class EcranHistogramme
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
            bCreer = new Button();
            bDessiner = new Button();
            lbMonPoint = new ListBox();
            pDessin = new Panel();
            SuspendLayout();
            // 
            // bCreer
            // 
            bCreer.Location = new Point(12, 317);
            bCreer.Name = "bCreer";
            bCreer.Size = new Size(75, 23);
            bCreer.TabIndex = 0;
            bCreer.Text = "Créer";
            bCreer.UseVisualStyleBackColor = true;
            bCreer.Click += bCreer_Click;
            // 
            // bDessiner
            // 
            bDessiner.Location = new Point(185, 317);
            bDessiner.Name = "bDessiner";
            bDessiner.Size = new Size(75, 23);
            bDessiner.TabIndex = 1;
            bDessiner.Text = "Dessiner";
            bDessiner.UseVisualStyleBackColor = true;
            bDessiner.Click += bDessiner_Click;
            // 
            // lbMonPoint
            // 
            lbMonPoint.FormattingEnabled = true;
            lbMonPoint.ItemHeight = 15;
            lbMonPoint.Location = new Point(289, 12);
            lbMonPoint.Name = "lbMonPoint";
            lbMonPoint.Size = new Size(371, 394);
            lbMonPoint.TabIndex = 2;
            // 
            // pDessin
            // 
            pDessin.BackColor = Color.White;
            pDessin.Location = new Point(12, 12);
            pDessin.Name = "pDessin";
            pDessin.Size = new Size(248, 266);
            pDessin.TabIndex = 3;
            pDessin.Paint += pDessin_Paint;
            // 
            // EcranHistogramme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pDessin);
            Controls.Add(lbMonPoint);
            Controls.Add(bDessiner);
            Controls.Add(bCreer);
            Name = "EcranHistogramme";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button bCreer;
        private Button bDessiner;
        private ListBox lbMonPoint;
        private Panel pDessin;
    }
}
