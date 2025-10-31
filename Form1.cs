using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Data.SqlClient;
using System.Configuration;



namespace Doviz_Ofisi
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        public SqlConnection baglanti = new SqlConnection("Data Source=BEYZA\\BEYZA_DEV;Initial Catalog=Kasa;Integrated Security=True;");
       
        private void Form1_Load_1(object sender, EventArgs e)
        {
            this.kasaHareketleriTableAdapter.Fill(this.kasaDataSet.KasaHareketleri);
            string bugun = "https://www.tcmb.gov.tr/kurlar/today.xml";
            var xmldosya = new XmlDocument();
            xmldosya.Load(bugun);

            string dolaralis = xmldosya.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteBuying").InnerXml;
            lblDolarAlis.Text = dolaralis;

            string dolarsatis = xmldosya.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerXml;
            lblDolarSatis.Text = dolarsatis;

            string euroalis = xmldosya.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteBuying").InnerXml;
            lblEuroAlis.Text = euroalis;

            string eurosatis = xmldosya.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling").InnerXml;
            lblEuroSatis.Text = eurosatis;

            KasayiGuncelle();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KasaHareketleri ORDER BY HareketID DESC", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnDolarAl_Click(object sender, EventArgs e)
        {
            txtKur.Text = lblDolarAlis.Text;
            txtKur.Tag = "USD";

        }

        private void btnDolarSat_Click(object sender, EventArgs e)
        {
            txtKur.Text = lblDolarSatis.Text;
            txtKur.Tag = "USD";
        }

        private void btnEuroAl_Click(object sender, EventArgs e)
        {
            txtKur.Text = lblEuroAlis.Text;
            txtKur.Tag = "EUR";
        }

        private void btnEuroSat_Click(object sender, EventArgs e)
        {
            txtKur.Text = lblEuroSatis.Text;
            txtKur.Tag = "EUR";
        }

        private void btnislem1_Click(object sender, EventArgs e)
        {
            double kur, miktar, tutar;
            kur = Convert.ToDouble(txtKur.Text);
            miktar = Convert.ToDouble(txtMiktar.Text);
            tutar = kur * miktar;
            txtTutar.Text = tutar.ToString("N2");

            KasayiGuncelle();
        }

        private void txtKur_TextChanged(object sender, EventArgs e)
        {
            txtKur.Text = txtKur.Text.Replace(".",",");
        }

        private void btnislem2_Click(object sender, EventArgs e)
        {
            double kur = Convert.ToDouble(txtKur.Text);           
            double miktar = Convert.ToDouble(txtMiktar.Text);     

            double adet = Math.Floor(miktar / kur);              
            double harcanan = adet * kur;                        
            double kalan = miktar - harcanan;                    

            txtTutar.Text = adet.ToString("N0");                  
            txtKalan.Text = kalan.ToString("N2");

            KasayiGuncelle();
        }

        private void KasayiGuncelle()
        {
            baglanti.Open();

            SqlCommand cmd = new SqlCommand("SELECT TOP 1 KasaTL, KasaUSD, KasaEUR FROM KasaHareketleri ORDER BY HareketID DESC", baglanti);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblTlBakiye.Text = Convert.ToDecimal(dr["KasaTL"]).ToString("N2") + " TL";
                    lblDolarBakiye.Text = Convert.ToDecimal(dr["KasaUSD"]).ToString("N2") + " USD";
                    lblEuroBakiye.Text = Convert.ToDecimal(dr["KasaEUR"]).ToString("N2") + " EUR";
                }

                dr.Close();
            baglanti.Close();
        }

        private void btnAl_Click(object sender, EventArgs e)
        {
            double kur = Convert.ToDouble(txtKur.Text);
            double miktar = Convert.ToDouble(txtMiktar.Text);
            double tutar = kur * miktar;
            txtTutar.Text = tutar.ToString("N2");

            // SQL'e kayıt ekle
            string paraBirimi = txtKur.Tag.ToString();
            string islemTipi = "Alış";

            // Son kasa durumunu çek
            double kasaTL = 0, kasaUSD = 0, kasaEUR = 0;
                baglanti.Open();
                SqlCommand sonKasa = new SqlCommand("SELECT TOP 1 KasaTL, KasaUSD, KasaEUR FROM KasaHareketleri ORDER BY HareketID DESC", baglanti);
                SqlDataReader dr = sonKasa.ExecuteReader();
                if (dr.Read())
                {
                    kasaTL = Convert.ToDouble(dr["KasaTL"]);
                    kasaUSD = Convert.ToDouble(dr["KasaUSD"]);
                    kasaEUR = Convert.ToDouble(dr["KasaEUR"]);
                }
                dr.Close();

                // Kasa güncelle
                kasaTL -= tutar;
                if (paraBirimi == "USD") kasaUSD += miktar;
                else kasaEUR += miktar;

                // Kayıt ekle
                SqlCommand cmd = new SqlCommand("INSERT INTO KasaHareketleri (Tarih, IslemTipi, ParaBirimi, Miktar, Kur, TutarTL, KasaTL, KasaUSD, KasaEUR) VALUES (@Tarih, @IslemTipi, @ParaBirimi, @Miktar, @Kur, @TutarTL, @KasaTL, @KasaUSD, @KasaEUR)", baglanti);
                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                cmd.Parameters.AddWithValue("@IslemTipi", islemTipi);
                cmd.Parameters.AddWithValue("@ParaBirimi", paraBirimi);
                cmd.Parameters.AddWithValue("@Miktar", miktar);
                cmd.Parameters.AddWithValue("@Kur", kur);
                cmd.Parameters.AddWithValue("@TutarTL", tutar);
                cmd.Parameters.AddWithValue("@KasaTL", kasaTL);
                cmd.Parameters.AddWithValue("@KasaUSD", kasaUSD);
                cmd.Parameters.AddWithValue("@KasaEUR", kasaEUR);
                cmd.ExecuteNonQuery();
            
                baglanti.Close();
                KasayiGuncelle();
        }

        private void btnSat_Click(object sender, EventArgs e)
        {
            double kur = Convert.ToDouble(txtKur.Text);
            double miktar = Convert.ToDouble(txtMiktar.Text);
            double tutar = kur * miktar;
            txtTutar.Text = tutar.ToString("N2");

            string paraBirimi = txtKur.Tag.ToString();
            string islemTipi = "Satış";

            double kasaTL = 0, kasaUSD = 0, kasaEUR = 0;
                baglanti.Open();
                SqlCommand sonKasa = new SqlCommand("SELECT TOP 1 KasaTL, KasaUSD, KasaEUR FROM KasaHareketleri ORDER BY HareketID DESC", baglanti);
                SqlDataReader dr = sonKasa.ExecuteReader();
                if (dr.Read())
                {
                    kasaTL = Convert.ToDouble(dr["KasaTL"]);
                    kasaUSD = Convert.ToDouble(dr["KasaUSD"]);
                    kasaEUR = Convert.ToDouble(dr["KasaEUR"]);
                }
                dr.Close();

                // Kasa güncelle
                kasaTL += tutar;
                if (paraBirimi == "USD") kasaUSD -= miktar;
                else kasaEUR -= miktar;

                SqlCommand cmd = new SqlCommand("INSERT INTO KasaHareketleri (Tarih, IslemTipi, ParaBirimi, Miktar, Kur, TutarTL, KasaTL, KasaUSD, KasaEUR) VALUES (@Tarih, @IslemTipi, @ParaBirimi, @Miktar, @Kur, @TutarTL, @KasaTL, @KasaUSD, @KasaEUR)", baglanti);
                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                cmd.Parameters.AddWithValue("@IslemTipi", islemTipi);
                cmd.Parameters.AddWithValue("@ParaBirimi", paraBirimi);
                cmd.Parameters.AddWithValue("@Miktar", miktar);
                cmd.Parameters.AddWithValue("@Kur", kur);
                cmd.Parameters.AddWithValue("@TutarTL", tutar);
                cmd.Parameters.AddWithValue("@KasaTL", kasaTL);
                cmd.Parameters.AddWithValue("@KasaUSD", kasaUSD);
                cmd.Parameters.AddWithValue("@KasaEUR", kasaEUR);
                cmd.ExecuteNonQuery();
            baglanti.Close();
            KasayiGuncelle();
        }

        private void btnyenile_Click(object sender, EventArgs e)
        {
            KasayiGuncelle();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KasaHareketleri ORDER BY HareketID DESC", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}

