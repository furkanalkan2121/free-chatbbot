using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFreeChatbot  // <-- Hata listesindeki Proje isminle aynı olmalı
{
    // "public partial class Form1 : Form" kısmı SİLİNMEMELİDİR.
    // Yoksa InitializeComponent hatası alırsın.
    public partial class Form1 : Form
    {
        // API Anahtarını buraya tekrar yapıştırman gerekecek:
        GeminiService gemini = new GeminiService("AIzaSyB97H8VwwezZ2DseAbDt5MCfsxugzNkmFs");

        public Form1()
        {
            InitializeComponent(); // <-- Bu satır hata veriyorsa, yukarıdaki ": Form" silinmiş demektir.
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            // Eğer kodda txtMessage altı kırmızıysa, Tasarım ekranında ismini değiştirmemişsindir.
            string mesaj = txtMessage.Text;

            if (string.IsNullOrWhiteSpace(mesaj)) return;

            EkranaYaz("Sen: " + mesaj);
            txtMessage.Clear();

            btnSend.Enabled = false;
            this.Text = "Yazıyor...";

            try
            {
                string cevap = await gemini.CevapGetir(mesaj);
                EkranaYaz("Bot: " + cevap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                btnSend.Enabled = true;
                this.Text = "Chat Bot";
            }
        }

        private void EkranaYaz(string metin)
        {
            // 1. İmleci en sona al
            txtHistory.SelectionStart = txtHistory.TextLength;
            txtHistory.SelectionLength = 0;

            // 2. Mesaja göre renk ve yön ayarla
            if (metin.StartsWith("Sen:"))
            {
                txtHistory.SelectionColor = Color.LightGreen; // Senin mesajın yeşil
                txtHistory.SelectionAlignment = HorizontalAlignment.Right; // Sağa yaslı
            }
            else
            {
                txtHistory.SelectionColor = Color.Cyan; // Botun mesajı mavi
                txtHistory.SelectionAlignment = HorizontalAlignment.Left; // Sola yaslı
            }

            // 3. Metni ekle
            txtHistory.AppendText(metin + "\n");

            // 4. Ayarları normale döndür (Sonraki yazılar bozulmasın)
            txtHistory.SelectionColor = Color.White;
            txtHistory.SelectionAlignment = HorizontalAlignment.Left;

            // 5. En aşağı kaydır
            txtHistory.ScrollToCaret();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Burası boş kalabilir, sorun değil.
            // Hatanın gitmesi için bu bloğun burada olması yeterli.
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHistory_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}