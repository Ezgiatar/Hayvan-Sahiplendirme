using MySql.Data.MySqlClient;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
namespace HayvanSahiplendirme
{
    public partial class Form1 : Form
    {
        MySqlConnection baglanti = new MySqlConnection(
        "Server=localhost;Database=hayvan_sahiplendirme;Uid=root;Pwd=;"
        );

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            baglanti.Open();

            MySqlCommand cmd = new MySqlCommand("KullaniciListele", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            Kullanýcýlar.DataSource = dt;

            baglanti.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            baglanti.Open();

            MySqlCommand cmd = new MySqlCommand("KullaniciEkle", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pAd", textBox1.Text);
            cmd.Parameters.AddWithValue("pSoyad", textBox2.Text);
            cmd.Parameters.AddWithValue("pTelefon", textBox3.Text);
            cmd.Parameters.AddWithValue("pEmail", textBox4.Text);
            cmd.Parameters.AddWithValue("pAdres", textBox5.Text);

            cmd.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Kullanýcý eklendi.");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnHayvanListele_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            MySqlCommand cmd = new MySqlCommand("HayvanListele", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvHayvanlar.DataSource = dt;

            baglanti.Close();
        }

        private void btnHayvanEkle_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            MySqlCommand cmd = new MySqlCommand("HayvanEkle", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pIsim", txtHayvanIsim.Text);
            cmd.Parameters.AddWithValue("pTur", txtTur.Text);
            cmd.Parameters.AddWithValue("pCins", txtCins.Text);
            cmd.Parameters.AddWithValue("pYas", txtYas.Text);
            cmd.Parameters.AddWithValue("pCinsiyet", txtCinsiyet.Text);
            cmd.Parameters.AddWithValue("pSaglikDurumu", txtSaglik.Text);

            cmd.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Hayvan eklendi.");
            btnHayvanListele.PerformClick();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnSahiplendir_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            MySqlCommand cmd = new MySqlCommand("SahiplendirmeEkle", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pKullaniciID", txtKullaniciID.Text);
            cmd.Parameters.AddWithValue("pHayvanID", txtHayvanID.Text);
            cmd.Parameters.AddWithValue("pTarih", txtTarih.Text);

            cmd.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Sahiplendirme tamamlandý.");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}


