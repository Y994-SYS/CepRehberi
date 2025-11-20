using CepRehberi.Models;
using System.Collections.Generic;

namespace CepRehberi.Services
{
	public static class ProjeServisi
	{
		public static List<ProjeOneri> GetProjeler()
		{
			return new List<ProjeOneri>
			{
                // 1. NOT ORTALAMASI HESAPLAMA
                new ProjeOneri
				{
					Baslik = "1. Not Ortalaması Hesaplama",
					Seviye = "Başlangıç",
					Tanim = "Kullanıcıdan vize ve final notunu alıp ortalamayı hesaplayan ve geçip kaldığını söyleyen uygulama.",
					GerekliAraclar = "• 2 adet Entry (Sayı girişi için)\n• 1 adet Button (Hesapla)\n• 1 adet Label (Sonuç göstermek için)",
					KodOrnegi = @"
// --- Değişkenler (Variables) ---
// Verileri hafızada tutmak için 'double' (ondalıklı sayı) kullanıyoruz.
double vize = Convert.ToDouble(txtVize.Text);
double final = Convert.ToDouble(txtFinal.Text);

// --- Aritmetik İşlem ---
// Ortalamayı hesaplıyoruz (Vize %40, Final %60 etkili olsun)
double ortalama = (vize * 0.4) + (final * 0.6);

// --- Karar Yapıları (If-Else) ---
// Eğer ortalama 50'den büyükse geçti, değilse kaldı.
if (ortalama >= 50)
{
    lblSonuc.Text = $""Ortalama: {ortalama} - GEÇTİNİZ! 🎉"";
    lblSonuc.TextColor = Colors.Green; // Yazıyı yeşil yap
}
else
{
    lblSonuc.Text = $""Ortalama: {ortalama} - KALDINIZ 😔"";
    lblSonuc.TextColor = Colors.Red; // Yazıyı kırmızı yap
}"
				},

                // 2. BASİT STOK TAKİBİ
                new ProjeOneri
				{
					Baslik = "2. Basit Stok Takibi",
					Seviye = "Başlangıç+",
					Tanim = "Ürünlerin adını bir listede tutup, ekrana yazdıran konsol mantığı uygulaması.",
					GerekliAraclar = "• 1 adet Entry (Ürün adı)\n• 2 adet Button (Ekle, Listele)\n• 1 adet Label veya ListView (Listeyi göstermek için)",
					KodOrnegi = @"
// --- Koleksiyonlar (List) ---
// Boyutu dinamik değişebilen bir liste tanımlıyoruz.
// Bu liste sınıf seviyesinde (en üstte) tanımlanmalı ki silinmesin.
List<string> urunler = new List<string>();

// --- Metot (Ekleme İşlemi) ---
void UrunEkle()
{
    string yeniUrun = txtUrunAdi.Text;
    
    // Listeye ekleme komutu: .Add()
    urunler.Add(yeniUrun); 
}

// --- Döngüler (Foreach) ---
void Listele()
{
    string tumListe = """";

    // Listedeki her bir elemanı tek tek gezer
    foreach (string urun in urunler)
    {
        tumListe += urun + ""\n""; // Alt alta ekle
    }

    lblListe.Text = tumListe;
}"
				},

                // 3. HESAP MAKİNESİ
                new ProjeOneri
				{
					Baslik = "3. Hesap Makinesi",
					Seviye = "Orta",
					Tanim = "İki sayı ile 4 işlem yapan uygulama. Metot kullanımı ve Switch-Case yapısı için idealdir.",
					GerekliAraclar = "• 2 adet Entry (Sayı 1, Sayı 2)\n• 4 adet Button (+, -, *, /)\n• 1 adet Label (Sonuç)",
					KodOrnegi = @"
// --- Parametreli Metot ---
// Dışarıdan iki sayı ve işlem türünü alan bir makine (metot) yapıyoruz.
void IslemYap(double s1, double s2, string islemTuru)
{
    double sonuc = 0;

    // --- Switch - Case ---
    // İşlem türüne göre farklı yollara sapar
    switch (islemTuru)
    {
        case ""topla"":
            sonuc = s1 + s2;
            break;
        case ""cikar"":
            sonuc = s1 - s2;
            break;
        case ""carp"":
            sonuc = s1 * s2;
            break;
        case ""bol"":
            if(s2 != 0) 
                sonuc = s1 / s2;
            else 
                lblSonuc.Text = ""Sıfıra bölünemez!"";
            break;
    }

    lblSonuc.Text = ""Sonuç: "" + sonuc;
}

// Butona tıklandığında metodu çağırırız:
// IslemYap(10, 5, ""topla"");"
				},

                // 4. KÜTÜPHANE (SINIF YAPISI)
                new ProjeOneri
				{
					Baslik = "4. Kütüphane Listesi",
					Seviye = "Orta",
					Tanim = "Nesne Yönelimli Programlama (OOP) mantığı. Kendi veri tipimizi (Kitap) oluşturacağız.",
					GerekliAraclar = "• Class (Sınıf) Dosyası\n• Entry ve Buttonlar",
					KodOrnegi = @"
// --- Sınıf (Class) Tanımlama ---
// Kitap diye bir taslak oluşturuyoruz.
public class Kitap
{
    // Özellikler (Properties)
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public int SayfaSayisi { get; set; }

    // Yapıcı Metot (Constructor) - Kitap oluşurken çalışır
    public Kitap(string ad, string yazar)
    {
        Ad = ad;
        Yazar = yazar;
    }
}

// --- Nesne (Object) Üretme ---
void KitapKaydet()
{
    // 'Kitap' sınıfından 'yeniKitap' adında bir nesne üretiyoruz.
    Kitap yeniKitap = new Kitap(""Nutuk"", ""M.K. Atatürk"");
    
    // Özelliklerine değer atıyoruz
    yeniKitap.SayfaSayisi = 500;

    // Bir listeye nesne olarak ekliyoruz
    kutuphaneListesi.Add(yeniKitap);
}"
				},

                // 5. BASİT GÜNLÜK (DOSYA İŞLEMLERİ)
                new ProjeOneri
                {
                    Baslik = "5. Basit Günlük",
                    Seviye = "İleri Başlangıç",
                    Tanim = "Yazılan notları telefonun hafızasına kalıcı olarak kaydeden uygulama.",
                    GerekliAraclar = "• Editor (Çok satırlı yazı alanı)\n• Button (Kaydet)\n• System.IO Kütüphanesi",
                    KodOrnegi = @"
using System.IO; // Dosya işlemleri için gerekli kütüphane

// Dosyanın kaydedileceği yol (Telefonun özel klasörü)
string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, ""gunluk.txt"");

void Kaydet()
{
    string metin = txtGunluk.Text;
    string tarih = DateTime.Now.ToString();

    // --- Dosyaya Yazma (Append) ---
    // Dosya yoksa oluşturur, varsa sonuna ekler.
    File.AppendAllText(dosyaYolu, $""\n--- {tarih} ---\n{metin}"");
    
    lblDurum.Text = ""Günlük kaydedildi!"";
}

void Oku()
{
    // --- Dosyadan Okuma ---
    if (File.Exists(dosyaYolu))
    {
        string icerik = File.ReadAllText(dosyaYolu);
        lblGecmis.Text = icerik;
    }
}"

                },
                 // 6. ÖĞRENCİ YÖNETİM SİSTEMİ (WinForms + SQL)
                     new ProjeOneri
                    {
	                  Baslik = "6. Öğrenci Yönetim Sistemi",
	                               Seviye = "İleri",
	                               Tanim = "SQL Veritabanı ile tam kapsamlı kayıt yönetimi (CRUD), arama, filtreleme ve Excel/PDF çıktı alma özellikleri.",
	                               GerekliAraclar = "• Visual Studio (Windows Forms)\n• SQL Server (LocalDB)\n• NuGet Paketleri: ClosedXML (Excel için), iTextSharp (PDF için)\n• DataGridView Aracı",
	                               KodOrnegi = @"
using System.Data.SqlClient; // SQL bağlantısı için şart
using ClosedXML.Excel;       // Excel çıktısı için
using iTextSharp.text;       // PDF işlemleri için

public partial class Form1 : Form
{
    // --- 1. VERİTABANI BAĞLANTISI ---
    // 'Data Source' veritabanının adresidir.
    // 'AttachDbFilename' projenin içindeki .mdf dosyasını işaret eder.
    SqlConnection baglanti = new SqlConnection(@""Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\OgrenciDB.mdf;Integrated Security=True;"");

    public Form1()
    {
        InitializeComponent();
    }

    // Form Yüklendiğinde (Load) Çalışacak Kodlar
    private void Form1_Load(object sender, EventArgs e)
    {
        // Tasarım kodları burada çağrılır...
        Listele(); // Tabloyu doldur
    }

    // --- 2. LİSTELEME METODU (READ) ---
    // Veritabanındaki tüm verileri çeker ve DataGridView'e aktarır.
    void Listele()
    {
        try
        {
            // SqlDataAdapter: Veriyi çeken aracıdır (Garson gibi)
            SqlDataAdapter da = new SqlDataAdapter(""SELECT * FROM Tbl_Ogrenci"", baglanti);
            DataTable dt = new DataTable(); // Hafızada sanal bir tablo oluştur
            da.Fill(dt);                    // Sanal tabloyu verilerle doldur
            dataGridView1.DataSource = dt;  // Ekrandaki ızgaraya (Grid) bağla
        }
        catch (Exception ex) { MessageBox.Show(""Hata: "" + ex.Message); }
    }

    // --- 3. EKLEME İŞLEMİ (CREATE) ---
    private void BtnEkle_Click(object sender, EventArgs e)
    {
        try
        {
            baglanti.Open(); // Bağlantıyı aç
            
            // Parametreli sorgu kullanıyoruz (SQL Injection saldırılarına karşı güvenli)
            SqlCommand komut = new SqlCommand(""INSERT INTO Tbl_Ogrenci (AD, SOYAD, YAŞ, SINIF, [OKUL NO]) VALUES (@p2,@p3,@p4,@p5,@p6)"", baglanti);
            
            // Kutulardan (TextBox) gelen verileri parametrelere ata
            komut.Parameters.AddWithValue(""@p2"", TxtAd.Text);
            komut.Parameters.AddWithValue(""@p3"", TxtSoyad.Text);
            komut.Parameters.AddWithValue(""@p4"", TxtYas.Text);
            komut.Parameters.AddWithValue(""@p5"", TxtSinif.Text);
            komut.Parameters.AddWithValue(""@p6"", TxtOkul.Text);
            
            komut.ExecuteNonQuery(); // Komutu çalıştır (Etkilenen satır sayısı döner)
            MessageBox.Show(""Kayıt Başarıyla Eklendi!"");
            
            Listele(); // Listeyi yenile ki yeni kayıt görünsün
            Temizle(); // Kutuları boşalt
        }
        catch (Exception ex) { MessageBox.Show(""Hata: "" + ex.Message); }
        finally { baglanti.Close(); } // Bağlantıyı mutlaka kapat
    }

    // --- 4. SİLME İŞLEMİ (DELETE) ---
    private void BtnSil_Click(object sender, EventArgs e)
    {
        // Kullanıcıya son bir kez soruyoruz
        if (MessageBox.Show(""Bu kaydı silmek istiyor musunuz?"", ""Uyarı"", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            try
            {
                baglanti.Open();
                // Sadece ID'ye göre silme yapıyoruz
                SqlCommand komut = new SqlCommand(""DELETE FROM Tbl_Ogrenci WHERE ID=@p1"", baglanti);
                komut.Parameters.AddWithValue(""@p1"", TxtID.Text);
                komut.ExecuteNonQuery();
                
                Listele();
                Temizle();
            }
            catch (Exception ex) { MessageBox.Show(""Hata: "" + ex.Message); }
            finally { baglanti.Close(); }
        }
    }

    // --- 5. GÜNCELLEME İŞLEMİ (UPDATE) ---
    private void BtnGuncelle_Click(object sender, EventArgs e)
    {
        try
        {
            baglanti.Open();
            // ID hariç diğer tüm alanları güncelliyoruz
            SqlCommand komut = new SqlCommand(""UPDATE Tbl_Ogrenci SET AD=@p1, SOYAD=@p2, YAŞ=@p3, SINIF=@p4, [OKUL NO]=@p5 WHERE ID=@p6"", baglanti);
            
            komut.Parameters.AddWithValue(""@p1"", TxtAd.Text);
            // ... diğer parametreler ...
            komut.Parameters.AddWithValue(""@p6"", TxtID.Text); // Hangi kayıt?
            
            komut.ExecuteNonQuery();
            Listele();
        }
        catch (Exception ex) { MessageBox.Show(""Güncelleme Hatası: "" + ex.Message); }
        finally { baglanti.Close(); }
    }

    // --- 6. ARAMA VE FİLTRELEME ---
    private void TxtARA_TextChanged(object sender, EventArgs e)
    {
        // 'LIKE' komutu ile içinde geçen harfleri ararız (% işareti joker karakterdir)
        SqlDataAdapter da = new SqlDataAdapter(""SELECT * FROM Tbl_Ogrenci WHERE AD LIKE @p1 OR SOYAD LIKE @p2"", baglanti);
        da.SelectCommand.Parameters.AddWithValue(""@p1"", ""%"" + TxtARA.Text + ""%"");
        da.SelectCommand.Parameters.AddWithValue(""@p2"", ""%"" + TxtARA.Text + ""%"");
        
        DataTable dt = new DataTable();
        da.Fill(dt);
        dataGridView1.DataSource = dt;
    }

    // --- 7. EXCEL'E AKTARMA (ClosedXML Kütüphanesi) ---
    private void BtnExcel_Click(object sender, EventArgs e)
    {
        using (SaveFileDialog sfd = new SaveFileDialog { Filter = ""Excel Dosyası|*.xlsx"" })
        {
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var wb = new XLWorkbook(); // Yeni bir Excel kitabı oluştur
                var ws = wb.Worksheets.Add(""Öğrenci Listesi""); // Sayfa ekle
                
                // Başlıkları Yaz
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    ws.Cell(1, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                
                // Satırları Yaz
                for (int r = 0; r < dataGridView1.Rows.Count; r++)
                    for (int c = 0; c < dataGridView1.Columns.Count; c++)
                        ws.Cell(r + 2, c + 1).Value = dataGridView1.Rows[r].Cells[c].Value?.ToString();
                
                wb.SaveAs(sfd.FileName); // Kaydet
                MessageBox.Show(""Excel dosyası oluşturuldu!"");
            }
        }
    }

    // --- 8. SATIRA TIKLAYINCA BİLGİLERİ KUTULARA DOLDUR ---
    private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) // Başlığa tıklanmadıysa
        {
            // Seçili satırı alıp Textbox'lara dağıtıyoruz
            int s = dataGridView1.SelectedCells[0].RowIndex;
            TxtID.Text = dataGridView1.Rows[s].Cells[0].Value.ToString();
            TxtAd.Text = dataGridView1.Rows[s].Cells[1].Value.ToString();
            // ...
        }
    }
}"

				}

			};
		}
	}
}