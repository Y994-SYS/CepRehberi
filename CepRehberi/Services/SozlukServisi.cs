using CepRehberi.Models;
using System.Collections.Generic;

namespace CepRehberi.Services
{
	public static class SozlukServisi
	{
		// KATEGORİLER EKLENMİŞ, TEKRAR EDENLER TEMİZLENMİŞ VE YENİ ALANLAR DOLDURULMUŞ TAM LİSTE:
		public static List<Kelime> GetKelimeler()
		{
			return new List<Kelime>
			{
				// --- C# ANAHTAR KELİMELERİ VE TİPLER ---
				new Kelime
				{
					Ingilizce = "class",
					Turkce = "Sınıf",
					Aciklama = "Nesne yönelimli programlamanın (OOP) temel yapı taşıdır. İçinde alanlar (field), özellikler (property), metotlar ve yapıcılar (constructor) bulunur.",
					Kategori = "OOP",
					Okunus = "kı-las",
					Ornek = "public class Ogrenci { public string Ad { get; set; } }"
				},
				new Kelime
				{
					Ingilizce = "namespace",
					Turkce = "İsim Uzayı",
					Aciklama = "Birbiriyle ilişkili sınıfları, enum'ları ve diğer türleri gruplayıp ad çakışmalarını önlemek için kullanılır. Proje içinde mantıksal organizasyon sağlar.",
					Kategori = "C# Temel",
					Okunus = "neym-speys",
					Ornek = "namespace MyApp.Services { ... }"
				},
				new Kelime
				{
					Ingilizce = "using",
					Turkce = "Kullanma",
					Aciklama = "Belirli bir namespace veya tipi dosya içinde kısa isimle kullanabilmenizi sağlar. Ayrıca kaynak yönetiminde (IDisposable) kısa ömürlü kullanım için blok da sağlar.",
					Kategori = "C# Temel",
					Okunus = "yu-zing",
					Ornek = "using System.Text;"
				},
				new Kelime
				{
					Ingilizce = "object",
					Turkce = "Nesne",
					Aciklama = "C#'taki tüm referans tiplerinin türediği en temel türdür. Değişkeni `object` olarak tanımlamak her tür veriyi tutmanızı sağlar fakat tip dönüşümü (casting) gerekebilir.",
					Kategori = "C# Temel",
					Okunus = "ob-jekt",
					Ornek = "object x = \"metin\";"
				},
				new Kelime
				{
					Ingilizce = "int",
					Turkce = "Tam Sayı",
					Aciklama = "32-bit tamsayı tipidir; negatif ve pozitif tam sayıları tutar. Sayma, indeksleme ve döngülerde sık kullanılır.",
					Kategori = "C# Temel",
					Okunus = "int",
					Ornek = "int sayi = 10;"
				},
				new Kelime
				{
					Ingilizce = "string",
					Turkce = "Metin",
					Aciklama = "Karakter dizilerini (metinleri) tutan referans tipidir. Birden çok metod ve uzantıyla çalışılır; dikkat: immutable (değişmez) bir yapıdır, değişiklikler yeni string oluşturur.",
					Kategori = "C# Temel",
					Okunus = "string",
					Ornek = "string ad = \"Ali\";"
				},
				new Kelime
				{
					Ingilizce = "bool",
					Turkce = "Mantıksal",
					Aciklama = "True/False (doğru/yanlış) değerlerini tutar. Koşullu ifadelerde (if, while) kullanılır.",
					Kategori = "C# Temel",
					Okunus = "buul",
					Ornek = "bool aktif = true;"
				},
				new Kelime
				{
					Ingilizce = "double / decimal / float",
					Turkce = "Ondalıklı Sayı",
					Aciklama = "Ondalıklı sayı tipleridir. `float` (tek duyarlılık), `double` (çift duyarlılık) genel hesaplar için; `decimal` parasal ve hassas finansal işlemler için tercih edilir.",
					Kategori = "C# Temel",
					Okunus = "dabıl / desimal / fıloat",
					Ornek = "decimal tutar = 99.95m;"
				},
				new Kelime
				{
					Ingilizce = "void",
					Turkce = "Boş / Değersiz",
					Aciklama = "Bir metodun geriye değer döndürmediğini belirtir. Yan etkili işlemler (ekrana yazma, dosyaya yazma) yapan metotlarda kullanılır.",
					Kategori = "C# Temel",
					Okunus = "void",
					Ornek = "public void Kaydet() { ... }"
				},
				new Kelime
				{
					Ingilizce = "public / private / protected",
					Turkce = "Erişim Belirleyiciler",
					Aciklama = "Bir sınıf üyesinin (alan, özellik, metot) nereden erişilebileceğini belirler. `public` her yerden, `private` sadece tanımlandığı sınıftan, `protected` ise türetilmiş sınıflardan erişime izin verir.",
					Kategori = "OOP",
					Okunus = "pablik / pray-vıt / pro-tek-tıd",
					Ornek = "public string Ad; // private int _yas;"
				},
				new Kelime
				{
					Ingilizce = "static",
					Turkce = "Statik",
					Aciklama = "Bir üyenin sınıf düzeyinde olduğunu, yani nesne örneği oluşturmadan kullanılabileceğini ifade eder. Örn `Math.PI` veya `static` helper metotlar.",
					Kategori = "C# Temel",
					Okunus = "sta-tik",
					Ornek = "public static double PI = 3.14;"
				},
				new Kelime
				{
					Ingilizce = "new",
					Turkce = "Yeni",
					Aciklama = "Bir sınıfın örneğini (instance) oluşturmak için kullanılır; ayrıca türetilen sınıfta gizlenmiş üyeyi yeniden tanımlamak için de kullanılabilir (`new` ile gömme).",
					Kategori = "OOP",
					Okunus = "niyuv",
					Ornek = "var o = new Ogrenci();"
				},

				// --- OOP TERİMLERİ ---
				new Kelime
				{
					Ingilizce = "Method / Function",
					Turkce = "Metot / Fonksiyon",
					Aciklama = "Belirli bir işi yapan, yeniden kullanılabilir kod bloğudur. Parametre alabilir ve değer döndürebilir; test edilebilirliği ve kod organizasyonunu artırır.",
					Kategori = "C# Temel",
					Okunus = "me-tot / fank-şın",
					Ornek = "public int Topla(int a, int b) => a + b;"
				},
				new Kelime
				{
					Ingilizce = "Property",
					Turkce = "Özellik",
					Aciklama = "Sınıf içindeki veriyi (alanı) güvenli şekilde dışarı açmak için kullanılan üyelerdir; `get` ve `set` blokları ile okunma/yazılma kontrolü yapılır.",
					Kategori = "OOP",
					Okunus = "pro-pör-ti",
					Ornek = "public string Ad { get; set; }"
				},
				new Kelime
				{
					Ingilizce = "Constructor",
					Turkce = "Yapıcı Metot",
					Aciklama = "Sınıftan nesne oluşturulduğunda çalışan özel metottur; başlangıç (initialization) işlemlerini yapar. Birden fazla overload olabilir.",
					Kategori = "OOP",
					Okunus = "kon-strak-tır",
					Ornek = "public Ogrenci(string ad) { this.Ad = ad; }"
				},
				new Kelime
				{
					Ingilizce = "Inheritance",
					Turkce = "Kalıtım / Miras Alma",
					Aciklama = "Bir sınıfın başka bir sınıftan (base) özellik ve metotları devralmasıdır. Kod tekrarını azaltır ve 'is-a' ilişkisini modellemeye yarar.",
					Kategori = "OOP",
					Okunus = "in-her-i-tıns",
					Ornek = "class Ogretmen : Insan { ... }"
				},
				new Kelime
				{
					Ingilizce = "Interface",
					Turkce = "Arayüz",
					Aciklama = "Sınıfların hangi metotları implement etmesi gerektiğini belirleyen sözleşmelerdir; gövdesiz üyeler içerir. Çoklu interface implementasyonu ile esnek tasarım sağlanır.",
					Kategori = "OOP",
					Okunus = "in-tır-feys",
					Ornek = "public interface ILogger { void Log(string msg); }"
				},
				new Kelime
				{
					Ingilizce = "Abstract Class",
					Turkce = "Soyut Sınıf",
					Aciklama = "Kısmen uygulanmış veya hiç uygulanmamış (abstract) metotlar içerebilen, doğrudan örneği alınamayan sınıftır. Ortak davranışları alt sınıflarda paylaşmak için kullanılır.",
					Kategori = "OOP",
					Okunus = "ab-strakt kı-las",
					Ornek = "public abstract class Sekil { ... }"
				},
				new Kelime
				{
					Ingilizce = "Polymorphism",
					Turkce = "Çok Biçimlilik",
					Aciklama = "Aynı arayüzün veya base sınıf referansının farklı türevlerde farklı davranışlar sergilemesi. `virtual`/`override` ile runtime’da metod seçimi yapılmasını sağlar.",
					Kategori = "OOP",
					Okunus = "po-li-mor-fi-zım",
					Ornek = "Sekil s = new Kare(); // Sekil s = new Daire();"
				},
				new Kelime
				{
					Ingilizce = "virtual",
					Turkce = "Sanal / Ezilebilir",
					Aciklama = "Bir metodun alt sınıflarda `override` edilerek farklı davranış sergilenebileceğini belirtir. Base sınıfta varsayılan davranış sağlar.",
					Kategori = "OOP",
					Okunus = "vör-çu-ıl",
					Ornek = "public virtual void Ciz() { ... }"
				},
				new Kelime
				{
					Ingilizce = "override",
					Turkce = "Ezmek",
					Aciklama = "Base sınıftaki `virtual` metodu, alt sınıfta kendi gövdesiyle yeniden tanımlamaktır. `override` ile polymorphism uygulanır.",
					Kategori = "OOP",
					Okunus = "o-vır-rayd",
					Ornek = "public override void Ciz() { ... }"
				},

				// --- AKIŞ KONTROLÜ VE HATA YÖNETİMİ ---
				new Kelime
				{
					Ingilizce = "if / else",
					Turkce = "Eğer / Değilse",
					Aciklama = "Koşula bağlı olarak farklı kod bloklarının çalıştırılmasını sağlar. `if (kosul) { ... } else { ... }` yapısıyla basit dallanma yapılır.",
					Kategori = "C# Temel",
					Okunus = "if / els",
					Ornek = "if (x > 0) { ... } else { ... }"
				},
				new Kelime
				{
					Ingilizce = "switch / case",
					Turkce = "Anahtar / Durum",
					Aciklama = "Bir değişkenin alabileceği birden fazla duruma göre farklı yollar izlemek için kullanılır; çok sayıda `if` yerine okunabilirlik sağlar.",
					Kategori = "C# Temel",
					Okunus = "sviç / keys",
					Ornek = "switch (gun) { case 1: ... break; }"
				},
				new Kelime
				{
					Ingilizce = "for / while / foreach",
					Turkce = "Döngüler",
					Aciklama = "Belirli bir kod bloğunu tekrar tekrar çalıştırmak için kullanılır. `for` sayaçla, `while` koşula bağlı, `foreach` koleksiyonlar için kullanılır.",
					Kategori = "C# Temel",
					Okunus = "for / vayl / for-iç",
					Ornek = "foreach (var item in liste) { ... }"
				},
				new Kelime
				{
					Ingilizce = "Exception",
					Turkce = "İstisna / Hata",
					Aciklama = "Program çalışması sırasında oluşan beklenmedik durumları temsil eder. Uygun şekilde yakalanıp (catch) ele alınmazsa uygulama çökebilir.",
					Kategori = "C# Temel",
					Okunus = "ek-sep-şın",
					Ornek = "throw new Exception(\"Hata oluştu!\");"
				},
				new Kelime
				{
					Ingilizce = "try / catch / finally",
					Turkce = "Dene / Yakala / Sonunda",
					Aciklama = "Riskli kod bloklarını (`try`) sarıp oluşacak hataları `catch` ile yakalar; `finally` bloğu ise her durumda çalışması gereken temizleme kodları için kullanılır.",
					Kategori = "C# Temel",
					Okunus = "tray / keç / fay-nı-li",
					Ornek = "try { ... } catch (Exception ex) { ... }"
				},

				// --- KOLEKSİYONLAR VE LINQ ---
				new Kelime
				{
					Ingilizce = "Array",
					Turkce = "Dizi",
					Aciklama = "Aynı tipte sabit boyutlu eleman koleksiyonudur. Performanslıdır ancak boyutu sabittir; eğer boyut değişecekse List<T> tercih edilir.",
					Kategori = "C# Temel",
					Okunus = "er-rey",
					Ornek = "int[] sayilar = new int[5];"
				},
				new Kelime
				{
					Ingilizce = "List<T>",
					Turkce = "Liste",
					Aciklama = "Dinamik boyutlu, tip güvenli bir koleksiyondur; eleman ekleme/çıkarma ve sıralama gibi işlemler kolaydır.",
					Kategori = "C# Temel",
					Okunus = "list (ti)",
					Ornek = "List<int> numbers = new List<int>();"
				},
				new Kelime
				{
					Ingilizce = "LINQ",
					Turkce = "Dil Entegreli Sorgu",
					Aciklama = "Koleksiyonlar veya veritabanları üzerinde SQL benzeri sorgular yazmayı sağlayan C# özelliğidir. `Where`, `Select`, `OrderBy` gibi uzantılarla çalışır.",
					Kategori = "LINQ",
					Okunus = "link",
					Ornek = "var sonuclar = items.Where(i => i.Fiyat > 10);"
				},
				new Kelime
				{
					Ingilizce = "Where (LINQ)",
					Turkce = "Filtrele",
					Aciklama = "Bir koleksiyondaki elemanları belirli bir koşula göre süzmek için kullanılır.",
					Kategori = "LINQ",
					Okunus = "veır",
					Ornek = "items.Where(i => i.Fiyat > 10)"
				},
				new Kelime
				{
					Ingilizce = "Select (LINQ)",
					Turkce = "Dönüştür / Yansıt",
					Aciklama = "Bir koleksiyondaki elemanlardan yeni bir form (projection) oluşturur; genelde anonim tipler veya DTO üretmek için kullanılır.",
					Kategori = "LINQ",
					Okunus = "se-lekt",
					Ornek = "items.Select(i => i.Ad)"
				},
				new Kelime
				{
					Ingilizce = "FirstOrDefault (LINQ)",
					Turkce = "İlk veya Varsayılan",
					Aciklama = "Koşula uyan koleksiyondaki ilk elemanı getirir; bulunamazsa tipin varsayılan değerini (referans tipse null) döndürür.",
					Kategori = "LINQ",
					Okunus = "först-or-di-folt",
					Ornek = "var item = items.FirstOrDefault(i => i.Id == 5);"
				},

				// --- SQL VE VERİTABANI ---
				new Kelime
				{
					Ingilizce = "Database (DB)",
					Turkce = "Veritabanı",
					Aciklama = "Verilerin kalıcı olarak saklandığı yapıdır; ilişkisel (SQL Server, MySQL) veya NoSQL (MongoDB) türleri vardır.",
					Kategori = "SQL",
					Okunus = "dey-ta-beyz",
					Ornek = "SQL Server, MySQL, MongoDB"
				},
				new Kelime
				{
					Ingilizce = "Query",
					Turkce = "Sorgu",
					Aciklama = "Veritabanından veri çekme, ekleme, güncelleme veya silme işlemini tanımlayan komuttur.",
					Kategori = "SQL",
					Okunus = "ku-e-ri",
					Ornek = "SELECT * FROM Ogrenciler"
				},
				new Kelime
				{
					Ingilizce = "Select",
					Turkce = "Seçmek",
					Aciklama = "Tablodan veri çekmek için kullanılan temel SQL komutudur.",
					Kategori = "SQL",
					Okunus = "se-lekt",
					Ornek = "SELECT * FROM Ogrenciler WHERE Yas > 18"
				},
				new Kelime
				{
					Ingilizce = "Insert",
					Turkce = "Eklemek",
					Aciklama = "Tabloya yeni bir kayıt (satır) eklemek için kullanılır.",
					Kategori = "SQL",
					Okunus = "in-sört",
					Ornek = "INSERT INTO Urunler (Ad) VALUES ('Kalem')"
				},
				new Kelime
				{
					Ingilizce = "Update",
					Turkce = "Güncellemek",
					Aciklama = "Tablodaki mevcut bir kaydı değiştirmek için kullanılır; WHERE ile filtrelenmezse tüm kayıtları etkileyebilir.",
					Kategori = "SQL",
					Okunus = "ap-deyt",
					Ornek = "UPDATE Urunler SET Fiyat = 10 WHERE Id = 1"
				},
				new Kelime
				{
					Ingilizce = "Delete",
					Turkce = "Silmek",
					Aciklama = "Tablodan kayıt silmek için kullanılır; WHERE şartı verilmezse tablodaki tüm kayıtlar silinebilir.",
					Kategori = "SQL",
					Okunus = "di-liit",
					Ornek = "DELETE FROM Urunler WHERE Id = 1"
				},
				new Kelime
				{
					Ingilizce = "Where",
					Turkce = "Nerede / Koşul",
					Aciklama = "Sorguyu filtrelemek için kullanılan ifadeyi belirtir; doğru koşul verilmezse yanlış veri çekilebilir.",
					Kategori = "SQL",
					Okunus = "veır",
					Ornek = "SELECT * FROM Ogrenciler WHERE Sinif = '10A'"
				},
				new Kelime
				{
					Ingilizce = "Join",
					Turkce = "Birleştirmek",
					Aciklama = "İlişkili tabloları ortak sütunlar üzerinden birleştirip tek sonuç seti elde etmeyi sağlar. `INNER JOIN`, `LEFT JOIN` gibi tipleri vardır.",
					Kategori = "SQL",
					Okunus = "co-in",
					Ornek = "... FROM Siparisler JOIN Musteriler ON ..."
				},
				new Kelime
				{
					Ingilizce = "Order By",
					Turkce = "Göre Sırala",
					Aciklama = "Sorgu sonuçlarını belirli bir veya birden çok sütuna göre artan (ASC) veya azalan (DESC) şekilde sıralar.",
					Kategori = "SQL",
					Okunus = "or-dır bay",
					Ornek = "ORDER BY Fiyat DESC"
				},
				new Kelime
				{
					Ingilizce = "Group By",
					Turkce = "Göre Grupla",
					Aciklama = "Satırları belirli bir sütuna göre gruplar; aggregate (COUNT, SUM) fonksiyonlarıyla birlikte kullanılır.",
					Kategori = "SQL",
					Okunus = "grup bay",
					Ornek = "SELECT Kategori, COUNT(*) FROM Urunler GROUP BY Kategori"
				},
				new Kelime
				{
					Ingilizce = "Count / Sum / Avg",
					Turkce = "Say / Topla / Ortalama",
					Aciklama = "Aggregate fonksiyonlardır; verilerin toplu özetini almak için kullanılır. `COUNT` adet, `SUM` toplam, `AVG` ortalama gibi sonuç verir.",
					Kategori = "SQL",
					Okunus = "ka-unt / sam / e-vı-rıç",
					Ornek = "SELECT COUNT(*) FROM Urunler"
				},
				new Kelime
				{
					Ingilizce = "Entity Framework (EF)",
					Turkce = "Entity Framework",
					Aciklama = "C# nesnelerini (entity) veritabanı tablolarına eşleyen bir ORM kütüphanesidir. SQL yazmadan CRUD işlemleri yapılmasını sağlar.",
					Kategori = "Entity Framework",
					Okunus = "en-ti-ti freym-vörk",
					Ornek = "var context = new MyDbContext();"
				},
				new Kelime
				{
					Ingilizce = "DbContext",
					Turkce = "Veritabanı Bağlamı",
					Aciklama = "EF içinde veritabanı bağlantısını ve entity setlerini yöneten ana sınıftır. `DbContext` üzerinden sorgular, ekleme ve transaction yönetimi yapılır.",
					Kategori = "Entity Framework",
					Okunus = "di-bi-kon-tekst",
					Ornek = "public class MyDbContext : DbContext { ... }"
				},
				new Kelime
				{
					Ingilizce = "Migration",
					Turkce = "Göç / Taşıma",
					Aciklama = "Kodda yapılan model değişikliklerini veritabanı şemasına uygulamak için kullanılan EF aracı. Versiyon kontrollü şema değişiklikleri sağlar.",
					Kategori = "Entity Framework",
					Okunus = "may-grey-şın",
					Ornek = "Add-Migration InitialCreate"
				},
				new Kelime
				{
					Ingilizce = "Primary Key (PK)",
					Turkce = "Birincil Anahtar",
					Aciklama = "Tablodaki her satırı benzersiz şekilde tanımlayan sütundur; genelde kimlik/id için kullanılır.",
					Kategori = "SQL",
					Okunus = "pray-me-ri kiy",
					Ornek = "public int Id { get; set; } // [Key]"
				},
				new Kelime
				{
					Ingilizce = "Foreign Key (FK)",
					Turkce = "Yabancı Anahtar",
					Aciklama = "Bir tablodaki sütunun başka bir tablonun primary key'ine referans vererek tablo ilişkisi kurmasını sağlar.",
					Kategori = "SQL",
					Okunus = "fo-rın kiy",
					Ornek = "public int KategoriId { get; set; }"
				},

				// --- DİĞER C# TEMEL ---
				new Kelime
				{
					Ingilizce = "return",
					Turkce = "Geri Döndür",
					Aciklama = "Bir metodun hesapladığı sonucu çağırana iletir ve metodu sonlandırır. Döndürülen tür metod imzasıyla uyumlu olmalıdır.",
					Kategori = "C# Temel",
					Okunus = "ri-törn",
					Ornek = "public int Topla(int a, int b) { return a + b; }"
				},
				new Kelime
				{
					Ingilizce = "var",
					Turkce = "Tür Çıkarımı",
					Aciklama = "Değişkenin tipinin derleyici tarafından otomatik belirlenmesini sağlar; okunurluğu artırır fakat tip karışıklığını gizleyebilir.",
					Kategori = "C# Temel",
					Okunus = "var",
					Ornek = "var liste = new List<int>();"
				},
				new Kelime
				{
					Ingilizce = "readonly",
					Turkce = "Sadece Okunabilir",
					Aciklama = "Alanların yalnızca oluşturulurken veya constructor içinde set edilmesine izin verir; runtime boyunca sabit kalan değerler için uygundur.",
					Kategori = "C# Temel",
					Okunus = "riid-on-li",
					Ornek = "private readonly string _connectionString;"
				},
				new Kelime
				{
					Ingilizce = "const",
					Turkce = "Sabit",
					Aciklama = "Derleme zamanında bilinen ve değişmeyecek değerleri tanımlamak için kullanılır; tipin sabit olduğu durumlarda `const` tercih edilir.",
					Kategori = "C# Temel",
					Okunus = "konst",
					Ornek = "const int Max = 100;"
				},
				new Kelime
				{
					Ingilizce = "enum",
					Turkce = "Sıralı Sabitler",
					Aciklama = "İsimlendirilmiş sabitler kümesini tanımlamak için kullanılır; okunabilirliği artırır.",
					Kategori = "C# Temel",
					Okunus = "i-nam",
					Ornek = "enum Gun { Pazartesi, Sali }"
				},
				new Kelime
				{
					Ingilizce = "null",
					Turkce = "Boş / Değer Yok",
					Aciklama = "Referans tipinin herhangi bir nesneye işaret etmediğini belirtir. `null` kullanımı `NullReferenceException` riski doğurur.",
					Kategori = "C# Temel",
					Okunus = "nal",
					Ornek = "string ad = null;"
				},
				new Kelime
				{
					Ingilizce = "null reference",
					Turkce = "Boş Nesne Hatası",
					Aciklama = "Bir nesne örneği (instance) oluşturulmadan onun üyelerine erişilmeye çalışıldığında ortaya çıkan hatadır. `if (obj != null)` ile engellenir.",
					Kategori = "C# Temel",
					Okunus = "nal re-fe-rıns",
					Ornek = "if (obj != null) { obj.Metot(); }"
				},
				new Kelime
				{
					Ingilizce = "null-coalescing (??)",
					Turkce = "Null Birleştirme Operatörü",
					Aciklama = "`null` olan bir değeri alternatif bir değerle değiştirmek için kullanılır.",
					Kategori = "C# Temel",
					Okunus = "nal ko-e-les-ing",
					Ornek = "string isim = gelenIsim ?? \"Bilinmiyor\";"
				},
				new Kelime
				{
					Ingilizce = "ternary operator (?:)",
					Turkce = "Üçlü Operatör",
					Aciklama = "Kısa if-else yazımı sağlar: `kosul ? dogruysa : yanlissa`. Tek satır içinde basit atamalar için okunaklıdır.",
					Kategori = "C# Temel",
					Okunus = "tör-nı-ri o-pı-rey-tır",
					Ornek = "string sonuc = (x > 0) ? \"Pozitif\" : \"Negatif\";"
				},

				// --- ASYNC / AWAIT ---
				new Kelime
				{
					Ingilizce = "async",
					Turkce = "Asenkron",
					Aciklama = "Bir metodun içinde `await` kullanılarak uzun süren işlemlerin (I/O, ağ, disk) bloklanmadan yürütülmesine izin verir.",
					Kategori = "Async / Await",
					Okunus = "e-sink",
					Ornek = "public async Task VeriGetir() { ... }"
				},
				new Kelime
				{
					Ingilizce = "await",
					Turkce = "Bekle",
					Aciklama = "`async` metodun içinde bir `Task` veya `Task<T>`'in tamamlanmasını beklemek için kullanılır; bekleme sırasında thread serbest kalır.",
					Kategori = "Async / Await",
					Okunus = "e-veyt",
					Ornek = "string data = await httpClient.GetStringAsync(url);"
				},
				new Kelime
				{
					Ingilizce = "Task",
					Turkce = "Görev",
					Aciklama = "Asenkron işlemleri temsil eden tiptir; tamamlanmayı, hatayı veya iptali yönetir.",
					Kategori = "Async / Await",
					Okunus = "task",
					Ornek = "public async Task Kaydet() { ... }"
				},
				new Kelime
				{
					Ingilizce = "Task<T>",
					Turkce = "Sonuç Döndüren Görev",
					Aciklama = "Asenkron bir işlemin tamamlandığında bir değer döndürmesini sağlayan generic versiyonudur.",
					Kategori = "Async / Await",
					Okunus = "task (ti)",
					Ornek = "public async Task<string> GetContentAsync() { ... }"
				},

				// --- BELLEK VE .NET ---
				new Kelime
				{
					Ingilizce = "stack",
					Turkce = "Yığın Bellek",
					Aciklama = "Metot çağrıları, lokal değişkenler ve dönüş adreslerinin saklandığı hızlı ve sınırlı bellek bölgesidir. Değişkenler otomatik ömürlü (scope) olur.",
					Kategori = "VS / .NET",
					Okunus = "stek",
					Ornek = "int a = 5; // Stack'te"
				},
				new Kelime
				{
					Ingilizce = "heap",
					Turkce = "Küp Bellek",
					Aciklama = "Dinamik olarak oluşturulan nesnelerin bulunduğu, esnek fakat yönetimi daha maliyetli bellek alanıdır. Garbage Collector tarafından temizlenir.",
					Kategori = "VS / .NET",
					Okunus = "hiip",
					Ornek = "Ogrenci o = new Ogrenci(); // Heap'te"
				},
				new Kelime
				{
					Ingilizce = "reference type",
					Turkce = "Referans Tipi",
					Aciklama = "Değerleri heap'te saklanan ve değişkenin bir nesneye referans tuttuğu tiplerdir (class, string, array). Kopyalandıklarında referans kopyalanır.",
					Kategori = "C# Temel",
					Okunus = "re-fe-rıns tayp",
					Ornek = "class Ogrenci { ... } // Referans tipi"
				},
				new Kelime
				{
					Ingilizce = "value type",
					Turkce = "Değer Tipi",
					Aciklama = "Değerleri doğrudan stack veya kapsayıcı yapının içinde tutan tiplerdir (int, bool, struct). Kopyalandıklarında bağımsız yeni kopyalar oluşur.",
					Kategori = "C# Temel",
					Okunus = "val-yu tayp",
					Ornek = "struct Nokta { ... } // Değer tipi"
				},

				// --- OOP İLERİ DÜZEY ---
				new Kelime
				{
					Ingilizce = "sealed",
					Turkce = "Mühürlü",
					Aciklama = "Bu sınıftan başka sınıfların türetilmesini engeller; genelde güvenlik veya performans sebepleriyle kullanılır.",
					Kategori = "OOP",
					Okunus = "si-ıld",
					Ornek = "sealed class Helper { }"
				},
				new Kelime
				{
					Ingilizce = "partial",
					Turkce = "Kısmi Sınıf",
					Aciklama = "Aynı sınıf tanımının birden fazla dosyaya bölünmesini sağlar; büyük sınıfları organize etmek veya otomatik üretilen kodla çalışmak için kullanılır.",
					Kategori = "C# Temel",
					Okunus = "par-şı-ıl",
					Ornek = "public partial class AnaForm { ... }"
				},
				new Kelime
				{
					Ingilizce = "base",
					Turkce = "Ana Sınıf Referansı",
					Aciklama = "Türemiş sınıftan base (üst) sınıfın metot ve constructor'larına erişmek için kullanılır.",
					Kategori = "OOP",
					Okunus = "beys",
					Ornek = "public Child(): base(param) { }"
				},
				new Kelime
				{
					Ingilizce = "this",
					Turkce = "Bu Nesne",
					Aciklama = "Geçerli örneğe (instance) referans verir; aynı isimli alan ve parametreleri ayırt etmek için kullanılır.",
					Kategori = "OOP",
					Okunus = "dis",
					Ornek = "this.ad = ad;"
				},

				// --- DEPENDENCY INJECTION ---
				new Kelime
				{
					Ingilizce = "Dependency Injection (DI)",
					Turkce = "Bağımlılık Enjeksiyonu",
					Aciklama = "Sınıfların bağımlılıklarını dışarıdan (constructor, property veya method) alarak gevşek bağlı (loosely-coupled) tasarım sağlar. Test edilebilirliği artırır.",
					Kategori = "Dependency Injection",
					Okunus = "di-pen-dın-si in-jek-şın",
					Ornek = "public MyController(ILogger logger) { ... }"
				},
				new Kelime
				{
					Ingilizce = "Service",
					Turkce = "Hizmet / Servis",
					Aciklama = "Uygulamadaki belirli iş mantığını gerçekleştiren sınıflardır (ör: KullaniciServisi). Genelde DI ile enjekte edilerek kullanılırlar.",
					Kategori = "Dependency Injection",
					Okunus = "sör-vis",
					Ornek = "public class KullaniciServisi { ... }"
				},
				new Kelime
				{
					Ingilizce = "Singleton",
					Turkce = "Tekil Servis",
					Aciklama = "Uygulama boyunca yalnızca bir örneği oluşturulan servis yaşam döngüsüdür; global durum tutmak için kullanılır.",
					Kategori = "Dependency Injection",
					Okunus = "sin-gıl-tın",
					Ornek = "services.AddSingleton<ICache, MyCache>();"
				},
				new Kelime
				{
					Ingilizce = "Scoped",
					Turkce = "İstek Başına Servis",
					Aciklama = "Web uygulamalarında genelde HTTP istek başına bir örnek oluşturulur; bir istek süresince paylaşılır fakat farklı isteklerde yeni örnek verilir.",
					Kategori = "Dependency Injection",
					Okunus = "skopd",
					Ornek = "services.AddScoped<IUnitOfWork, UnitOfWork>();"
				},
				new Kelime
				{
					Ingilizce = "Transient",
					Turkce = "Geçici Servis",
					Aciklama = "Her seferinde yeni bir örnek oluşturulur; kısa ömürlü, yan etkisiz servisler için uygundur.",
					Kategori = "Dependency Injection",
					Okunus = "tren-zi-ınt",
					Ornek = "services.AddTransient<IEmailService, EmailService>();"
				},

				// --- .NET ARAÇLARI VE DOSYA İŞLEMLERİ ---
				new Kelime
				{
					Ingilizce = "File",
					Turkce = "Dosya Sınıfı",
					Aciklama = "Dosya oluşturma, okuma, yazma ve silme gibi işlemler için statik yardımcı metodlar sunar.",
					Kategori = "VS / .NET",
					Okunus = "fayl",
					Ornek = "File.ReadAllText(\"veri.txt\");"
				},
				new Kelime
				{
					Ingilizce = "Stream",
					Turkce = "Akış",
					Aciklama = "Büyük veriyi parça parça okumak/yazmak için kullanılan soyutlamadır (FileStream, MemoryStream gibi).",
					Kategori = "VS / .NET",
					Okunus = "striim",
					Ornek = "using (FileStream fs = new FileStream(...)) { ... }"
				},
				new Kelime
				{
					Ingilizce = "Directory",
					Turkce = "Klasör Yönetimi",
					Aciklama = "Klasör oluşturma, silme ve içeriğini listeleme işlemlerini sağlayan sınıftır.",
					Kategori = "VS / .NET",
					Okunus = "di-rek-to-ri",
					Ornek = "Directory.CreateDirectory(\"C:\\YeniKlasor\");"
				},
				new Kelime
				{
					Ingilizce = "Serialization",
					Turkce = "Serileştirme",
					Aciklama = "Bir nesnenin bellekteki durumunu (ör: bir C# objesi) dizi/JSON/XML gibi bir formata çevirme işlemidir.",
					Kategori = "VS / .NET",
					Okunus = "se-ri-yı-li-zey-şın",
					Ornek = "string json = JsonSerializer.Serialize(nesne);"
				},
				new Kelime
				{
					Ingilizce = "Deserialization",
					Turkce = "Ters Serileştirme",
					Aciklama = "Serileştirilmiş veriyi tekrar C# nesnesine çevirme işlemidir; JSON -> obje gibi.",
					Kategori = "VS / .NET",
					Okunus = "di-se-ri-yı-li-zey-şın",
					Ornek = "Ogrenci o = JsonSerializer.Deserialize<Ogrenci>(json);"
				},
				new Kelime
				{
					Ingilizce = "JSON",
					Turkce = "JavaScript Nesne Gösterimi",
					Aciklama = "Veri alışverişi için kullanılan hafif, metin tabanlı formattır; API'lerde yaygın olarak kullanılır.",
					Kategori = "VS / .NET",
					Okunus = "cey-sın",
					Ornek = "{ \"Ad\": \"Ali\", \"Yas\": 30 }"
				},
				new Kelime
				{
					Ingilizce = "HttpClient",
					Turkce = "Web İstek Aracı",
					Aciklama = "HTTP istekleri göndermek ve almak için kullanılan sınıftır; asenkron (`GetAsync`, `PostAsync`) metodları ile API entegrasyonu yapar.",
					Kategori = "VS / .NET",
					Okunus = "eyç-ti-ti-pi klaynt",
					Ornek = "var client = new HttpClient();"
				},
				new Kelime
				{
					Ingilizce = "Form",
					Turkce = "Pencere",
					Aciklama = "WinForms uygulamalarında kullanılan ana pencere bileşenidir; kontrol ve event tabanlı UI mantığı içerir.",
					Kategori = "VS / .NET",
					Okunus = "form",
					Ornek = "public partial class Form1 : Form { ... }"
				},
				new Kelime
				{
					Ingilizce = "Control",
					Turkce = "Bileşen",
					Aciklama = "Button, TextBox gibi kullanıcı arayüzü elemanlarının genel adıdır; görsel davranış ve etkileşim içerir.",
					Kategori = "VS / .NET",
					Okunus = "kon-trol",
					Ornek = "Button btn = new Button();"
				},

				// --- OLAYLAR (EVENTS) ---
				new Kelime
				{
					Ingilizce = "Event",
					Turkce = "Olay",
					Aciklama = "Belirli bir durum gerçekleştiğinde (ör: butona tıklama) tetiklenen bildiridir; subscriber (abone) tanımlanarak tepki verilir.",
					Kategori = "C# Temel",
					Okunus = "i-vent",
					Ornek = "button.Click += OnClick;"
				},
				new Kelime
				{
					Ingilizce = "Event Handler",
					Turkce = "Olay İşleyici",
					Aciklama = "Olay tetiklendiğinde çalıştırılan metot veya delegate'dir.",
					Kategori = "C# Temel",
					Okunus = "i-vent hend-lır",
					Ornek = "void OnClick(object s, EventArgs e) { ... }"
				},

				// --- İKİNCİ LİSTEDEN GELEN YENİ TERİMLER ---
				new Kelime
				{
					Ingilizce = "Variable",
					Turkce = "Değişken",
					Aciklama = "Veri saklamak için kullanılan isimlendirilmiş hafıza alanıdır; scope ve tipleri önemlidir.",
					Kategori = "C# Temel",
					Okunus = "ve-ri-y-ıbıl",
					Ornek = "int sayi = 5;"
				},
				new Kelime
				{
					Ingilizce = "Operator",
					Turkce = "Operatör",
					Aciklama = "Veri üzerinde işlem yapan semboller (aritmetik, karşılaştırma, mantıksal). Örn `+`, `-`, `==`, `&&`.",
					Kategori = "C# Temel",
					Okunus = "o-pı-rey-tır",
					Ornek = "int toplam = 5 + 3;"
				},
				new Kelime
				{
					Ingilizce = "Condition",
					Turkce = "Koşul",
					Aciklama = "Kod akışını belirlemek için kullanılan boolean ifadeler (if, switch içinde). Doğru/yanlış sonucu akışı belirler.",
					Kategori = "C# Temel",
					Okunus = "kın-di-şın",
					Ornek = "if (yas > 18) { ... }"
				},
				new Kelime
				{
					Ingilizce = "Scope",
					Turkce = "Kapsam",
					Aciklama = "Bir değişkenin veya üyenin erişilebilir olduğu kod bloğu veya yaşam alanıdır. Lokal scope dışındaki erişimler hata verir.",
					Kategori = "C# Temel",
					Okunus = "skop",
					Ornek = "if (true) { int x = 5; } // x 'scope' dışı"
				},
				new Kelime
				{
					Ingilizce = "Casting",
					Turkce = "Tür Dönüştürme",
					Aciklama = "Bir değişkenin türünü başka türe çevirmek; explicit cast (`(int)x`) veya `Convert`/`TryParse` yöntemleri ile yapılır.",
					Kategori = "C# Temel",
					Okunus = "kes-ting",
					Ornek = "double d = 5.5; int i = (int)d;"
				},
				new Kelime
				{
					Ingilizce = "Encapsulation",
					Turkce = "Kapsülleme",
					Aciklama = "Sınıf içindeki verileri dış dünyadan gizleyip kontrollü erişim sağlama prensibidir; property ve erişim belirleyicilerle uygulanır.",
					Kategori = "OOP",
					Okunus = "en-kap-su-ley-şın",
					Ornek = "private int _yas; public int Yas { get; ... }"
				},
				new Kelime
				{
					Ingilizce = "Abstraction",
					Turkce = "Soyutlama",
					Aciklama = "Sistem karmaşıklığını azaltmak için gereksiz ayrıntıları gizleyip sadece gerekli özellikleri sunma yaklaşımıdır. Interface veya abstract class ile somutlaştırılır.",
					Kategori = "OOP",
					Okunus = "ab-strak-şın",
					Ornek = "IDatabase db = new SqlDatabase(); db.Kaydet();"
				},
				new Kelime
				{
					Ingilizce = "Overload",
					Turkce = "Aşırı Yükleme",
					Aciklama = "Aynı isimli metodun farklı parametre listeleriyle birden fazla tanımlanmasıdır; kullanıcının ihtiyacına göre uygun overload seçilir.",
					Kategori = "OOP",
					Okunus = "o-vır-load",
					Ornek = "Topla(int a, int b); Topla(double a, double b);"
				},
				new Kelime
				{
					Ingilizce = "Garbage Collector",
					Turkce = "Çöp Toplayıcı",
					Aciklama = "Managed heap'teki kullanılmayan nesneleri arka planda algılayıp bellekten temizleyen .NET runtime bileşenidir.",
					Kategori = "VS / .NET",
					Okunus = "gar-bıç ko-lek-tır",
					Ornek = "GC.Collect(); // (Genelde gerekmez)"
				},
				new Kelime
				{
					Ingilizce = "Delegate",
					Turkce = "Temsilci",
					Aciklama = "Metot referansı taşıyan türdür; callback mekanizmalarında ve event tanımlarında sıklıkla kullanılır.",
					Kategori = "C# Gelişmiş",
					Okunus = "de-lı-gıt",
					Ornek = "public delegate void BildirimHandler(string mesaj);"
				},
				new Kelime
				{
					Ingilizce = "Lambda Expression",
					Turkce = "Lambda İfadesi",
					Aciklama = "Kısa inline fonksiyon yazma yoludur; LINQ ve event handler'larda sıkça kullanılır. Örn `x => x.Age > 18`",
					Kategori = "C# Gelişmiş",
					Okunus = "lam-da ek-spre-şın",
					Ornek = "var yetiskinler = liste.Where(x => x.Age > 18);"
				},
				new Kelime
				{
					Ingilizce = "Dictionary",
					Turkce = "Sözlük",
					Aciklama = "Anahtar–değer (key-value) koleksiyonudur; hızlı arama için uygundur.",
					Kategori = "C# Temel",
					Okunus = "dik-şı-ne-ri",
					Ornek = "Dictionary<string, int> yaslar = new ...;"
				},
				new Kelime
				{
					Ingilizce = "Debug",
					Turkce = "Hata Ayıklama",
					Aciklama = "Kodun adım adım çalıştırılarak davranışının incelenmesi sürecidir; breakpoint, watch ve step-over/into araçları kullanılır.",
					Kategori = "VS / .NET",
					Okunus = "di-bag",
					Ornek = "Visual Studio'da F5'e basmak."
				},
				new Kelime
				{
					Ingilizce = "Extension Method",
					Turkce = "Genişletme Metodu",
					Aciklama = "Mevcut tiplere instance metot ekler gibi davranan statik metotlardır; `this` anahtar kelimesi ile tanımlanır.",
					Kategori = "C# Gelişmiş",
					Okunus = "ek-sten-şın me-tot",
					Ornek = "public static bool IsNullOrEmpty(this string s)"
				},
				new Kelime
				{
					Ingilizce = "Record",
					Turkce = "Kayıt",
					Aciklama = "Özellikle immutable (değişmez) veri taşıyıcıları için kullanılan, eşitlik ve kopyalama kolaylığı sunan referans tipi (C# 9+).",
					Kategori = "C# Gelişmiş",
					Okunus = "ri-kord",
					Ornek = "public record Ogrenci(string Ad, string Soyad);"
				},
				new Kelime
				{
					Ingilizce = "Struct",
					Turkce = "Yapı",
					Aciklama = "Değer tipi olarak tanımlanan, küçük veri kümeleri için uygun hafif tipi temsil eder. Kopyalama semantics'i value type olduğundan dikkatli kullanılmalıdır.",
					Kategori = "C# Temel",
					Okunus = "strakt",
					Ornek = "public struct Nokta { public int X; public int Y; }"
				},
				new Kelime
				{
					Ingilizce = "Thread",
					Turkce = "İş Parçacığı",
					Aciklama = "Uygulama içinde bağımsız yürütme birimidir; çoklu thread ile paralellik sağlanır fakat senkronizasyon (lock, mutex) konularına dikkat edilmelidir.",
					Kategori = "C# Gelişmiş",
					Okunus = "tred",
					Ornek = "Thread t = new Thread(Metot); t.Start();"
				}

			}; // Return listesi burada kapanır
		} // GetKelimeler metodu burada kapanır
	} // SozlukServisi sınıfı burada kapanır
} // namespace burada kapanır