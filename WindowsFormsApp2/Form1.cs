using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class btnSil : Form
    {
        public btnSil()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string gorev = txtGorev.Text.Trim();

            if (!string.IsNullOrEmpty(gorev))
            {
                lstGorevler.Items.Add(gorev);
                txtGorev.Clear();
            }
            else
            {
                MessageBox.Show("Lütfen bir görev girin.");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstGorevler.SelectedIndex != -1)
            {
                lstGorevler.Items.RemoveAt(lstGorevler.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir görev seçin.");
            }
        }

        private void btnTamamlandi_Click(object sender, EventArgs e)
        {
            if (lstGorevler.SelectedIndex != -1)
            {
                string seciliGorev = lstGorevler.SelectedItem.ToString();

                // Zaten tamamlandı olarak işaretlenmiş mi kontrol et
                if (!seciliGorev.StartsWith("✔ "))
                {
                    // Görevi tamamlandı olarak işaretle
                    lstGorevler.Items[lstGorevler.SelectedIndex] = "✔ " + seciliGorev;
                }
                else
                {
                    MessageBox.Show("Bu görev zaten tamamlandı olarak işaretlenmiş.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen tamamlandı olarak işaretlemek için bir görev seçin.");
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            int seciliIndex = lstGorevler.SelectedIndex;
            string yeniGorev = txtGorev.Text.Trim();  // Yalnızca txtGorev kullanıyoruz

            if (seciliIndex >= 0 && !string.IsNullOrEmpty(yeniGorev))
            {
                bool tamamlandiMi = lstGorevler.Items[seciliIndex].ToString().StartsWith("✔ ");
                if (tamamlandiMi)
                {
                    lstGorevler.Items[seciliIndex] = "✔ " + yeniGorev;
                }
                else
                {
                    lstGorevler.Items[seciliIndex] = yeniGorev;
                }

                txtGorev.Clear();
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir görev seçin ve yeni metni girin.");
            }
        }

        private void txtGorev_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
