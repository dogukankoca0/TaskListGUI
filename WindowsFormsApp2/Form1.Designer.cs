namespace WindowsFormsApp2
{
    partial class btnSil
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnEkle = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnTamamlandi = new System.Windows.Forms.Button();
            this.lstGorevler = new System.Windows.Forms.ListBox();
            this.txtGorev = new System.Windows.Forms.TextBox();
            this.btnDuzenle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnEkle.ForeColor = System.Drawing.Color.Black;
            this.btnEkle.Location = new System.Drawing.Point(30, 73);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(79, 27);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Görev Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Salmon;
            this.button2.Location = new System.Drawing.Point(115, 73);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(79, 27);
            this.button2.TabIndex = 1;
            this.button2.Text = "Görev Sil";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTamamlandi
            // 
            this.btnTamamlandi.BackColor = System.Drawing.Color.PaleGreen;
            this.btnTamamlandi.Location = new System.Drawing.Point(330, 75);
            this.btnTamamlandi.Name = "btnTamamlandi";
            this.btnTamamlandi.Size = new System.Drawing.Size(124, 25);
            this.btnTamamlandi.TabIndex = 2;
            this.btnTamamlandi.Text = "Görev Tamamlandı";
            this.btnTamamlandi.UseVisualStyleBackColor = false;
            this.btnTamamlandi.Click += new System.EventHandler(this.btnTamamlandi_Click);
            // 
            // lstGorevler
            // 
            this.lstGorevler.FormattingEnabled = true;
            this.lstGorevler.Items.AddRange(new object[] {
            " "});
            this.lstGorevler.Location = new System.Drawing.Point(30, 202);
            this.lstGorevler.Name = "lstGorevler";
            this.lstGorevler.Size = new System.Drawing.Size(424, 147);
            this.lstGorevler.TabIndex = 3;
            // 
            // txtGorev
            // 
            this.txtGorev.Location = new System.Drawing.Point(30, 37);
            this.txtGorev.Name = "txtGorev";
            this.txtGorev.Size = new System.Drawing.Size(424, 20);
            this.txtGorev.TabIndex = 4;
            this.txtGorev.TextChanged += new System.EventHandler(this.txtGorev_TextChanged);
            // 
            // btnDuzenle
            // 
            this.btnDuzenle.BackColor = System.Drawing.Color.Khaki;
            this.btnDuzenle.Location = new System.Drawing.Point(200, 73);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(124, 27);
            this.btnDuzenle.TabIndex = 5;
            this.btnDuzenle.Text = "Görevi Düzenle";
            this.btnDuzenle.UseVisualStyleBackColor = false;
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            // 
            // btnSil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.ClientSize = new System.Drawing.Size(484, 392);
            this.Controls.Add(this.btnDuzenle);
            this.Controls.Add(this.txtGorev);
            this.Controls.Add(this.lstGorevler);
            this.Controls.Add(this.btnTamamlandi);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnEkle);
            this.Name = "btnSil";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnTamamlandi;
        private System.Windows.Forms.ListBox lstGorevler;
        private System.Windows.Forms.TextBox txtGorev;
        private System.Windows.Forms.Button btnDuzenle;
    }
}

