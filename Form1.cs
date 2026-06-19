using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace NotYoneticisi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=OkulDB;Integrated Security=True");
            SqlCommand komut = new SqlCommand("INSERT INTO OgrenciNotlari(Ad,Soyad,Numara,Edebiyat,Matematik,Fen)VALUES (@p1,@p2,@p3,@p4,@p5,@p6)", baglanti);
            komut.Parameters.AddWithValue("@p1", textBox1.Text);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            komut.Parameters.AddWithValue("@p3", Convert.ToInt32(textBox3.Text));
            komut.Parameters.AddWithValue("@p4", Convert.ToInt16(textBox4.Text));
            komut.Parameters.AddWithValue("@p5", Convert.ToInt16(textBox5.Text));
            komut.Parameters.AddWithValue("@p6", Convert.ToInt16(textBox6.Text));
            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci notları Başarıyla veri tabanına kaydedildi");
        }
    }
}
