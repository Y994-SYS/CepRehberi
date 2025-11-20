using CepRehberi.Models;
using System.Collections.Generic;

namespace CepRehberi.Services
{
	public static class VeriServisi
	{
		public static List<KonuDetay> GetKonular()
		{
			// OKUNUŞ EKLENMİŞ VE ÖRNEKLER GENİŞLETİLMİŞ TAM LİSTE:
			return new List<KonuDetay>
			{
				// TEMELLER
				new KonuDetay
				{
					Baslik = "Değişken (Variable)",
					Tanim = "Verileri geçici olarak hafızada tutmak için kullanılan 'kutucuklardır'. Her değişkenin bir tipi (int, string, bool) ve bir adı vardır.",
					OrnekKod = "string isim = \"Ahmet\";  // Metinsel veri\nint yas = 25;            // Tam sayı\nbool ogrenciMi = true; // Mantıksal (Evet/Hayır)\ndouble maas = 1500.75;  // Ondalıklı (genel amaçlı)\ndecimal bakiye = 200.50m; // Ondalıklı (parasal)",
					Okunus = "ve-ri-y-ıbıl"
				},
				new KonuDetay
				{
					Baslik = "Veri Tipleri (Data Types)",
					Tanim = "Değişkenlerin tutabileceği veri türünü belirler. Değer tipleri (int, bool, double) ve Referans tipleri (string, class, object) olarak ikiye ayrılır.",
					OrnekKod = "int sayi = 10;        // Tam sayı\nstring yazi = \"Merhaba\"; // Metin\nbool aktif = true;    // Mantıksal\ndouble ondalik = 10.5;\ndecimal para = 100.25m;",
					Okunus = "dey-ta tayps"
				},
				new KonuDetay
				{
					Baslik = "Operatörler (Operators)",
					Tanim = "Değişkenler üzerinde matematiksel (+, -, *), karşılaştırma (==, !=, <) veya mantıksal (&&, ||) işlemler yapan sembollerdir.",
					OrnekKod = "int x = 10 + 5; // x = 15 (Atama ve Toplama)\nbool esitMi = (x == 15); // true (Karşılaştırma)\n\n// Mantıksal VE (&&) - İki koşul da doğru olmalı\nif (x > 10 && esitMi)\n{\n    // Koşul sağlanır\n}",
					Okunus = "o-pı-rey-tırs"
				},

				// AKIŞ KONTROLÜ
				new KonuDetay
				{
					Baslik = "if / else (Koşullu İfadeler)",
					Tanim = "Programın akışını bir koşula göre yönlendirir. Koşul doğruysa (true) 'if' bloğu, yanlışsa (false) 'else' bloğu (veya 'else if') çalışır.",
					OrnekKod = "int yas = 20;\nif (yas >= 18)\n{\n    Console.WriteLine(\"Ehliyet alabilirsiniz.\");\n}\nelse if (yas == 17)\n{\n    Console.WriteLine(\"1 yıl beklemeniz gerek.\");\n}\nelse\n{\n    Console.WriteLine(\"Ehliyet alamazsınız.\");\n}",
					Okunus = "if / els"
				},
				new KonuDetay
				{
					Baslik = "switch / case",
					Tanim = "Bir değişkenin değerini birden fazla 'case' (durum) ile karşılaştırmak için kullanılır. 'if/else if' zincirinin daha temiz bir alternatifidir.",
					OrnekKod = "int gun = 2;\nstring gunAdi;\nswitch (gun)\n{\n    case 1: \n        gunAdi = \"Pazartesi\"; \n        break;\n    case 2: \n        gunAdi = \"Salı\"; \n        break;\n    default: \n        gunAdi = \"Geçersiz gün\"; \n        break;\n}\n// gunAdi = \"Salı\"\n\n// C# 8+ (Modern 'switch expression')\nstring tip = gun switch {\n    1 => \"Hafta İçi\",\n    6 => \"Hafta Sonu\",\n    _ => \"Diğer\"\n};",
					Okunus = "sviç / keys"
				},
				new KonuDetay
				{
					Baslik = "for Döngüsü",
					Tanim = "Belirli bir sayıda (veya koşul sağlandığı sürece) bir kod bloğunu tekrar tekrar çalıştırmak için kullanılır. Başlangıç, koşul ve artış olmak üzere 3 bölümden oluşur.",
					OrnekKod = "// 0'dan 4'e kadar 5 kez yazar (0, 1, 2, 3, 4)\nfor (int i = 0; i < 5; i++)\n{\n    Console.WriteLine(i);\n}\n\n// 10'dan 0'a geriye sayma (10, 8, 6...)\nfor (int j = 10; j >= 0; j -= 2)\n{\n    // ...\n}",
					Okunus = "for luup"
				},
				new KonuDetay
				{
					Baslik = "while Döngüsü",
					Tanim = "Belirli bir koşul 'true' olduğu sürece bir kod bloğunu çalıştırır. Koşul en başta kontrol edilir. Koşul 'false' olursa döngüye hiç girilmeyebilir.",
					OrnekKod = "int sayac = 0;\nwhile (sayac < 3)\n{\n    Console.WriteLine(sayac);\n    sayac++; // Artırmazsanız sonsuz döngü olur!\n}\n// 0, 1, 2 yazar\n\n// do-while en az 1 kez çalışır\ndo\n{\n    //... (koşul false bile olsa 1 kez çalışır)\n} while (false);",
					Okunus = "vayl luup"
				},

				// VERİ YAPILARI
				new KonuDetay
				{
					Baslik = "Dizi (Array)",
					Tanim = "Aynı tipteki birden fazla veriyi tek bir değişken altında tutmaya yarar. Boyutu sabittir, baştan belirlenir ve değiştirilemez.",
					OrnekKod = "// 5 elemanlı bir 'string' dizisi\nstring[] isimler = new string[5];\nisimler[0] = \"Ali\"; // İlk eleman (indeks 0)\nisimler[4] = \"Veli\"; // Son eleman (indeks 4)\n\n// Diziyi doğrudan başlatma\nint[] sayilar = { 10, 20, 30 };\nint ilkSayi = sayilar[0]; // 10",
					Okunus = "er-rey"
				},
				new KonuDetay
				{
					Baslik = "List<T> (Koleksiyon)",
					Tanim = "Dizilere (Array) benzeyen ama boyutu dinamik olarak büyüyüp küçülebilen gelişmiş bir koleksiyon yapısıdır. En sık kullanılan koleksiyondur.",
					OrnekKod = "// String listesi oluşturma\nList<string> isimler = new List<string>();\n\n// Ekleme\nisimler.Add(\"Ahmet\");\nisimler.Add(\"Mehmet\");\n\n// Çıkarma\nisimler.Remove(\"Ahmet\");\n\n// Elemana erişim (indeks ile)\nstring ilkIsim = isimler[0]; // Mehmet\n\n// Eleman sayısı\nint count = isimler.Count; // 1",
					Okunus = "list (ti)"
				},

				// OOP TEMELLERİ
				new KonuDetay
				{
					Baslik = "Sınıf (Class)",
					Tanim = "Nesne Yönelimli Programlamanın (OOP) temel taşıdır. İçinde özellikler (properties) ve metotlar (methods) tutan bir şablondur. Bir 'plan' gibidir.",
					OrnekKod = "public class Araba\n{\n    // Özellik (Property)\n    public string Renk { get; set; }\n    public int Yil { get; set; }\n\n    // Metot (Method)\n    public void Calistir()\n    {\n        // Motoru çalıştırır\n    }\n}",
					Okunus = "kı-las"
				},
				new KonuDetay
				{
					Baslik = "Nesne (Object)",
					Tanim = "Sınıf (Class) şablonundan 'new' anahtar kelimesi kullanılarak oluşturulan, hafızada yer tutan 'örnektir' (instance). Plandan yapılan ev gibidir.",
					OrnekKod = "// 'Araba' sınıfından 2 farklı nesne oluşturma\nAraba araba1 = new Araba();\naraba1.Renk = \"Kırmızı\";\naraba1.Yil = 2020;\n\nAraba araba2 = new Araba();\naraba2.Renk = \"Mavi\";\naraba2.Yil = 2022;",
					Okunus = "ob-jekt"
				},
				new KonuDetay
				{
					Baslik = "Metot (Method)",
					Tanim = "Belirli bir işi yapmak için yazılan kod bloğudur. 'Fonksiyon' olarak da bilinir. Geriye bir değer döndürebilir (int, string) veya döndürmeyebilir (void).",
					OrnekKod = "// Geriye değer döndürmeyen metot (void)\npublic void SelamVer(string isim)\n{\n    Console.WriteLine(\"Merhaba, \" + isim);\n}\n\n// Geriye 'int' tipinde değer döndüren metot\npublic int Topla(int sayi1, int sayi2)\n{\n    return sayi1 + sayi2;\n}\n\n// Kullanımı:\nSelamVer(\"Ali\");\nint sonuc = Topla(10, 5); // sonuc = 15",
					Okunus = "me-tot"
				},
				new KonuDetay
				{
					Baslik = "Constructor (Yapıcı Metot)",
					Tanim = "Bir sınıftan 'new' anahtar kelimesiyle yeni bir nesne (object) oluşturulduğunda otomatik olarak çalışan özel bir metottur. Genellikle başlangıç değerlerini atamak için kullanılır.",
					OrnekKod = "public class Araba\n{\n    public string Renk;\n\n    // Bu bir yapıcı metottur (Sınıfla aynı isimde)\n    public Araba(string baslangicRenk)\n    {\n        this.Renk = baslangicRenk;\n    }\n}\n\n// Kullanımı (Rengi girmek zorunlu):\nAraba maviAraba = new Araba(\"Mavi\");\n// maviAraba.Renk = \"Mavi\"",
					Okunus = "kon-strak-tır"
				},
				new KonuDetay
				{
					Baslik = "Property (Özellik)",
					Tanim = "Bir sınıfın verilerini (private field) dışarıya kontrollü bir şekilde açmak için kullanılan yapılardır. 'get' (okuma) ve 'set' (yazma) blokları içerir. 'Auto-property' en sık kullanılanıdır.",
					OrnekKod = "public class Ogrenci\n{\n    // Auto-property (Kısa yol, en sık kullanılan)\n    public string Ad { get; set; }\n\n    // Full-property (Özel mantık eklemek için)\n    private int _yas;\n    public int Yas\n    {\n        get { return _yas; }\n        set \n        {\n            if (value >= 0) // Kontrol ekleme\n                _yas = value; \n        }\n    }\n}",
					Okunus = "pro-pör-ti"
				},

				// İLERİ OOP
				new KonuDetay
				{
					Baslik = "Kalıtım (Inheritance)",
					Tanim = "OOP'nin temel direklerinden biridir. Bir sınıfın (child/derived) başka bir sınıfın (parent/base) özelliklerini ve metotlarını miras almasını sağlar. ':' sembolü ile kullanılır.",
					OrnekKod = "// Ana Sınıf (Base)\npublic class Arac\n{\n    public int Hiz { get; set; }\n    public void GazVer() { /* ... */ }\n}\n\n// Miras Alan Sınıf (Derived)\npublic class Araba : Arac\n{\n    public int KapiSayisi { get; set; }\n}\n\n// Kullanım:\nAraba araba = new Araba();\naraba.Hiz = 100;      // 'Arac' sınıfından geldi\naraba.GazVer();   // 'Arac' sınıfından geldi\naraba.KapiSayisi = 4; // 'Araba' sınıfından",
					Okunus = "in-her-i-tıns"
				},
				new KonuDetay
				{
					Baslik = "Çok Biçimlilik (Polymorphism)",
					Tanim = "OOP'nin temel direklerinden biridir. 'Aynı' isimdeki bir metodun, miras alınan alt sınıflarda farklı davranabilmesi (ezilmesi) demektir. 'virtual' (ezilebilir) ve 'override' (ezen) anahtar kelimeleriyle sağlanır.",
					OrnekKod = "public class Hayvan\n{\n    // Ezilebilir (virtual) metot\n    public virtual void SesCikar()\n    {\n        Console.WriteLine(\"Hayvan sesi\");\n    }\n}\n\npublic class Kedi : Hayvan\n{\n    // Metodu eziyoruz (override)\n    public override void SesCikar()\n    {\n        Console.WriteLine(\"Miyav\");\n    }\n}\n\n// Kullanımı:\nHayvan hayvan1 = new Hayvan();\nHayvan kedi1 = new Kedi();\n\nhayvan1.SesCikar(); // \"Hayvan sesi\"\nkedi1.SesCikar();   // \"Miyav\" (Override edildi)",
					Okunus = "po-li-mor-fi-zım"
				},
				new KonuDetay
				{
					Baslik = "Interface (Arayüz)",
					Tanim = "Sınıflara 'ne yapmaları gerektiğini' söyleyen bir 'sözleşmedir' (contract). İçinde sadece metot imzaları ve özellikler barındırır, kod içermez. Bir sınıf birden fazla arayüzü uygulayabilir (implement edebilir).",
					OrnekKod = "// Bu sözleşmeyi imzalayan herkes 'Log' metodu yazmak ZORUNDA\npublic interface ILogger\n{\n    void Log(string message);\n}\n\npublic class FileLogger : ILogger\n{\n    public void Log(string message)\n    {\n        // Kodu dosyaya yaz\n    }\n}\n\npublic class DatabaseLogger : ILogger\n{\n    public void Log(string message)\n    {\n        // Kodu veritabanına yaz\n    }\n}",
					Okunus = "in-tır-feys"
				},
				new KonuDetay
				{
					Baslik = "Abstract Class (Soyut Sınıf)",
					Tanim = "Kalıtım için 'base' (temel) olarak tasarlanmış, 'new' ile doğrudan nesnesi oluşturulamayan sınıflardır. Hem tamamlanmış (kod içeren) hem de 'soyut' (abstract - içi boş) metotlar barındırabilir.",
					OrnekKod = "public abstract class Sekil\n{\n    // Normal özellik (Miras alınır)\n    public string Renk { get; set; }\n\n    // Soyut metot (İçi boş, miras alan yazmak ZORUNDA)\n    public abstract double AlanHesapla();\n}\n\npublic class Kare : Sekil\n{\n    public double Kenar { get; set; }\n\n    // Soyut metodu ezmek zorundayız (override)\n    public override double AlanHesapla()\n    {\n        return Kenar * Kenar;\n    }\n}",
					Okunus = "ab-strakt kı-las"
				},

				// DİĞER KONULAR
				new KonuDetay
				{
					Baslik = "static",
					Tanim = "'static' anahtar kelimesi, bir üyenin (metot veya özellik) sınıfa ait olduğunu, nesneye (instance) ait olmadığını belirtir. 'new' ile oluşturulmadan, doğrudan SınıfAdı.MetotAdı şeklinde kullanılır.",
					OrnekKod = "public class Matematik\n{\n    public static double PI = 3.14;\n\n    public static int Topla(int a, int b)\n    {\n        return a + b;\n    }\n}\n\n// Kullanımı (new Matematik() GEREKMEZ):\nint sonuc = Matematik.Topla(5, 10);      // sonuc = 15\ndouble piDegeri = Matematik.PI; // 3.14",
					Okunus = "sta-tik"
				},
				new KonuDetay
				{
					Baslik = "try-catch-finally (Hata Yön.)",
					Tanim = "Program çalışırken oluşabilecek beklenmedik hataları (Exception) yönetmek için kullanılır. Hata riski olan kod 'try' bloğuna, hata yakalandığında çalışacak kod 'catch' bloğuna, her durumda çalışacak kod 'finally' bloğuna yazılır.",
					OrnekKod = "try\n{\n    // Hata riski olan kod\n    int sayi = 10 / 0; // Hata! (Sıfıra bölme)\n}\ncatch (DivideByZeroException ex)\n{\n    // Sadece bu özel hatayı yakala\n    Console.WriteLine(\"Sıfıra bölemezsin!\");\n}\ncatch (Exception ex)\n{\n    // Diğer tüm hatalar\n    Console.WriteLine(\"Genel hata: \" + ex.Message);\n}\nfinally\n{\n    // Hata olsun veya olmasın her zaman çalışır\n    Console.WriteLine(\"İşlem tamamlandı.\");\n}",
					Okunus = "tray-keç-fay-nı-li"
				},
				new KonuDetay
				{
					Baslik = "LINQ (Language Integrated Query)",
					Tanim = "C# içine entegre edilmiş bir sorgulama dilidir. SQL'e benzer bir sözdizimi ile koleksiyonlar (List, Array) veya veritabanları (Entity Framework) üzerinde filtreleme, sıralama ve sorgulama yapmayı sağlar.",
					OrnekKod = "// 'sayilar' listesindeki 5'ten büyük sayıları bul\nList<int> sayilar = new List<int> { 1, 5, 8, 12 };\n\n// 1. Metot Sözdizimi (Method Syntax - En yaygın)\nvar buyukSayilar = sayilar.Where(s => s > 5).ToList();\n\n// 2. Sorgu Sözdizimi (Query Syntax - SQL'e benzer)\nvar buyukSayilarSql = from s in sayilar\n                      where s > 5\n                      select s;",
					Okunus = "link"
				},
				 // SQL TEMELLERİ
				new KonuDetay
				{
					Baslik = "SQL Nedir? (SELECT)",
					Tanim = "SQL (Structured Query Language), veritabanlarından veri çekmek (SELECT), eklemek (INSERT), güncellemek (UPDATE) ve silmek (DELETE) için kullanılan standart sorgu dilidir.",
					OrnekKod = "-- Ogrenciler tablosundaki tüm sütunları (*) getir\nSELECT * FROM Ogrenciler;\n\n-- Sadece 'Ad' ve 'Sehir' sütunlarını getir\nSELECT Ad, Sehir FROM Ogrenciler;",
					Okunus = "es-kü-el (se-lekt)"
				},
				new KonuDetay
				{
					Baslik = "SQL - WHERE (Filtreleme)",
					Tanim = "'WHERE' anahtar kelimesi, bir sorgudan dönen kayıtları belirli bir koşula göre filtrelemek için kullanılır.",
					OrnekKod = "-- Sadece 'Ankara' şehrindeki öğrencileri getir\nSELECT * FROM Ogrenciler\nWHERE Sehir = 'Ankara';\n\n-- Yaşı 20'den büyük olanlar\nSELECT * FROM Ogrenciler\nWHERE Yas > 20;",
					Okunus = "es-kü-el (veır)"
				},
				new KonuDetay
				{
					Baslik = "SQL - AND / OR / NOT",
					Tanim = "'WHERE' koşulunda birden fazla filtreyi birleştirmek için kullanılan mantıksal operatörlerdir. 'AND' (ve), 'OR' (veya), 'NOT' (değil).",
					OrnekKod = "-- Yaşı 20'den büyük VE Ankara'da olanlar\nSELECT * FROM Ogrenciler\nWHERE Yas > 20 AND Sehir = 'Ankara';\n\n-- İstanbul VEYA İzmir'de olanlar\nSELECT * FROM Ogrenciler\nWHERE Sehir = 'İstanbul' OR Sehir = 'İzmir';\n\n-- Ankara'da OLMAYANLAR\nSELECT * FROM Ogrenciler\nWHERE NOT Sehir = 'Ankara';",
					Okunus = "end / or / nat"
				},
				new KonuDetay
				{
					Baslik = "SQL - ORDER BY (Sıralama)",
					Tanim = "Sorgu sonuçlarını belirli bir sütuna göre artan (ASC - varsayılan) veya azalan (DESC) sırada düzenler.",
					OrnekKod = "-- Öğrencileri ada göre A'dan Z'ye sırala (ASC varsayılandır)\nSELECT * FROM Ogrenciler\nORDER BY Ad;\n\n-- Öğrencileri yaşa göre büyükten küçüğe sırala\nSELECT * FROM Ogrenciler\nORDER BY Yas DESC;",
					Okunus = "or-dır bay"
				},

				// VERİ İŞLEME (DML)
				new KonuDetay
				{
					Baslik = "SQL - INSERT INTO",
					Tanim = "Bir tabloya yeni bir kayıt (satır) eklemek için kullanılır.",
					OrnekKod = "-- Ogrenciler tablosuna yeni kayıt ekle\nINSERT INTO Ogrenciler (Ad, Soyad, Sehir, Yas)\nVALUES ('Ali', 'Yılmaz', 'Bursa', 22);",
					Okunus = "in-sört in-tu"
				},
				new KonuDetay
				{
					Baslik = "SQL - UPDATE",
					Tanim = "Bir tablodaki mevcut bir kaydı güncellemek için kullanılır. 'WHERE' koşulu hayati önem taşır, yoksa tüm tabloyu günceller!",
					OrnekKod = "-- ID'si 5 olan öğrencinin şehrini 'Antalya' yap\nUPDATE Ogrenciler\nSET Sehir = 'Antalya', Yas = 23\nWHERE OgrenciID = 5;\n\n-- DİKKAT! WHERE KOŞULU OLMAZSA TÜM TABLO GÜNCELLENİR!",
					Okunus = "ap-deyt"
				},
				new KonuDetay
				{
					Baslik = "SQL - DELETE",
					Tanim = "Bir tablodan bir veya daha fazla kaydı silmek için kullanılır. 'WHERE' koşulu burada da hayati önem taşır, yoksa tüm tablo silinir!",
					OrnekKod = "-- ID'si 5 olan öğrenciyi sil\nDELETE FROM Ogrenciler\nWHERE OgrenciID = 5;\n\n-- DİKKAT! WHERE KOŞULU OLMAZSA TÜM TABLO SİLİNİR!",
					Okunus = "di-liit"
				},

				// İLERİ SEVİYE SORGULAMA
				new KonuDetay
				{
					Baslik = "SQL - TOP / LIMIT",
					Tanim = "Sorgu sonucundan sadece belirli sayıda (veya yüzdelik) kayıt döndürmek için kullanılır. (SQL Server'da TOP, MySQL/PostgreSQL'de LIMIT kullanılır)",
					OrnekKod = "-- En yaşlı 10 öğrenciyi getir (SQL Server)\nSELECT TOP 10 * FROM Ogrenciler\nORDER BY Yas DESC;\n\n-- En yaşlı 10 öğrenciyi getir (MySQL)\nSELECT * FROM Ogrenciler\nORDER BY Yas DESC\nLIMIT 10;",
					Okunus = "tap / li-mit"
				},
				new KonuDetay
				{
					Baslik = "SQL - Aggregate (COUNT, SUM, AVG)",
					Tanim = "Toplama fonksiyonlarıdır. 'COUNT' (sayı), 'SUM' (toplam), 'AVG' (ortalama), 'MIN' (en düşük), 'MAX' (en yüksek) değerleri hesaplar. 'AS' ile yeniden adlandırılır.",
					OrnekKod = "-- Toplam öğrenci sayısı\nSELECT COUNT(*) AS OgrenciSayisi FROM Ogrenciler;\n\n-- Öğrencilerin yaş ortalaması\nSELECT AVG(Yas) AS OrtalamaYas FROM Ogrenciler;\n\n-- En yüksek yaş\nSELECT MAX(Yas) AS EnYasli FROM Ogrenciler;",
					Okunus = "e-gri-gıt (ka-unt, sam, e-vı-rıç)"
				},
				new KonuDetay
				{
					Baslik = "SQL - GROUP BY (Gruplama)",
					Tanim = "'GROUP BY', toplama (aggregate) fonksiyonlarını belirli bir sütuna (veya sütunlara) göre gruplayarak uygulamak için kullanılır. Genellikle 'COUNT', 'SUM' vb. ile birlikte kullanılır.",
					OrnekKod = "-- Her şehirde kaç öğrenci olduğunu say\nSELECT Sehir, COUNT(*) AS OgrenciSayisi\nFROM Ogrenciler\nGROUP BY Sehir\nORDER BY OgrenciSayisi DESC;",
					Okunus = "grup bay"
				},
				new KonuDetay
				{
					Baslik = "SQL - JOIN (Tabloları Birleştirme)",
					Tanim = "İlişkisel veritabanlarında, iki veya daha fazla tabloyu ortak bir sütun (genellikle Primary Key ve Foreign Key) üzerinden birleştirmek için kullanılır. 'INNER JOIN' en sık kullanılanıdır.",
					OrnekKod = "-- Öğrenciler ve Notlar tablolarını birleştir (Sadece eşleşenler)\nSELECT O.Ad, N.Ders, N.Notu\nFROM Ogrenciler O\nINNER JOIN Notlar N ON O.OgrenciID = N.OgrenciID;\n\n-- Notu olmasa bile tüm öğrencileri getir (LEFT JOIN)\nSELECT O.Ad, N.Notu\nFROM Ogrenciler O\nLEFT JOIN Notlar N ON O.OgrenciID = N.OgrenciID;",
					Okunus = "co-in"
				},

				// VERİTABANI YÖNETİMİ (DDL)
				new KonuDetay
				{
					Baslik = "SQL - CREATE TABLE",
					Tanim = "Veritabanında yeni bir tablo oluşturmak için kullanılır. Sütun adları ve veri tipleri (INT, VARCHAR, DATE vb.) belirtilir.",
					OrnekKod = "CREATE TABLE Ogrenciler (\n    OgrenciID INT PRIMARY KEY IDENTITY(1,1),\n    Ad VARCHAR(50) NOT NULL,\n    Soyad VARCHAR(50),\n    Yas INT\n);",
					Okunus = "kri-eyt tey-bıl"
				},
				new KonuDetay
				{
					Baslik = "SQL - ALTER TABLE",
					Tanim = "Mevcut bir tablonun yapısını değiştirmek (sütun eklemek, silmek veya değiştirmek) için kullanılır.",
					OrnekKod = "-- Ogrenciler tablosuna 'Sehir' sütunu ekle\nALTER TABLE Ogrenciler\nADD Sehir VARCHAR(50);\n\n-- 'Yas' sütununu sil\nALTER TABLE Ogrenciler\nDROP COLUMN Yas;",
					Okunus = "ol-tır tey-bıl"
				},
				new KonuDetay
				{
					Baslik = "SQL - DROP TABLE",
					Tanim = "Mevcut bir tabloyu tüm verileri ve yapısıyla birlikte veritabanından kalıcı olarak siler.",
					OrnekKod = "-- Ogrenciler tablosunu sil (DİKKAT: Geri alınamaz!)\nDROP TABLE Ogrenciler;",
					Okunus = "drop tey-bıl"
				},
				new KonuDetay
				{
					Baslik = "SQL - Primary Key (Birincil A.)",
					Tanim = "Tablodaki her bir satırı benzersiz (unique) kılan sütun veya sütunlardır. Boş (NULL) olamaz ve genellikle otomatik artar (IDENTITY).",
					OrnekKod = "CREATE TABLE Urunler (\n    UrunID INT NOT NULL PRIMARY KEY,\n    UrunAdi VARCHAR(100)\n);",
					Okunus = "pray-me-ri kiy"
				},
				new KonuDetay
				{
					Baslik = "SQL - Foreign Key (Yabancı A.)",
					Tanim = "Bir tablodaki sütunu, başka bir tablonun Birincil Anahtarına (Primary Key) bağlayan anahtardır. İlişkisel bütünlüğü sağlar (örn: olmayan bir müşteriye sipariş girilemez).",
					OrnekKod = "-- Siparisler tablosu, Musteriler tablosuna bağlanır\nCREATE TABLE Siparisler (\n    SiparisID INT PRIMARY KEY,\n    MusteriID INT,\n    FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID)\n);",
					Okunus = "fo-rın kiy"
				},
				new KonuDetay
				{
					Baslik = "SQL - Stored Procedure (Saklı Y.)",
					Tanim = "Veritabanı sunucusunda derlenmiş ve saklanmış, tekrar tekrar çağrılabilen SQL komut setidir. Performansı artırır ve güvenliği sağlar.",
					OrnekKod = "-- Öğrenci getiren bir prosedür oluşturma\nCREATE PROCEDURE sp_GetOgrenciByID\n    @ID INT\nAS\nBEGIN\n    SELECT * FROM Ogrenciler WHERE OgrenciID = @ID\nEND;\n\n-- Çalıştırma:\nEXEC sp_GetOgrenciByID 5;",
					Okunus = "stord pro-si-cır"
				},
				new KonuDetay
				{
					Baslik = "Entity Framework Core (EF Core)",
					Tanim = "Microsoft'un geliştirdiği bir ORM (Object-Relational Mapper) aracıdır. C# sınıflarımızı (Models) kullanarak SQL veritabanı işlemleri (SELECT, INSERT, UPDATE, DELETE) yapmamızı sağlar. Bize ham SQL sorgusu yazdırmaz.",
					OrnekKod = "// 1. Veritabanı bağlantısını temsil eden Context sınıfı\npublic class AppDbContext : DbContext\n{\n    public DbSet<Ogrenci> Ogrenciler { get; set; }\n}\n\n// 2. Kullanımı (LINQ ile)\nvar tumOgrenciler = context.Ogrenciler.ToList();\n\n// 3. Ankara'daki öğrencileri bulma (LINQ & EF Core)\nvar ankaradakiler = context.Ogrenciler\n    .Where(o => o.Sehir == \"Ankara\")\n    .ToList();",
					Okunus = "en-ti-ti freym-vörk kor"
				}

				// --- YENİ SQL KONULARI BİTİŞ ---
			};

		}
	}
}