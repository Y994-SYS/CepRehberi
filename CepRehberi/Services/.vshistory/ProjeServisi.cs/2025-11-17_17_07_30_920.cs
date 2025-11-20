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
				}
			};
		}
	}
}