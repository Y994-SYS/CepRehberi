using CepRehberi.Models;
using System.Collections.Generic;

namespace CepRehberi.Services
{
	public  class StudioServisi
	{
		public  List<StudioTerim> GetTerimler()
		{
			// ESKİ LİSTEYİ TAMAMEN BUNUNLA DEĞİŞTİR:
			return new List<StudioTerim>
			{
                // --- GENEL KONTROL ÖZELLİKLERİ (TÜM ARAÇLARDA VAR) ---
                new StudioTerim
				{
					Terim = "Genel Özellikler (Standart)",
					Turkce = "Standart Özellikler (Hepsinde Var)",
					Tanim = "Aşağıdaki araçların (Label, Button, Entry, StackLayout vb.) neredeyse tamamı bu ortak özellikleri miras alır. Tekrar etmemek için burada listelenmiştir.",
					OrnekOzellikler =
						"• x:Name: (En Önemli) Kontrolün C# kod tarafındaki adı.\n" +
						"• IsVisible: (bool) Kontrol görünür mü? (true/false)\n" +
						"• IsEnabled: (bool) Kontrol etkileşime açık mı? (true/false)\n" +
						"• WidthRequest: (double) İstenen genişlik.\n" +
						"• HeightRequest: (double) İstenen yükseklik.\n" +
						"• Margin: (Thickness) Kontrolün dış kenar boşluğu.\n" +
						"• Padding: (Thickness) Kontrolün iç kenar boşluğu.\n" +
						"• HorizontalOptions: (LayoutOptions) Yatayda nasıl hizalanacağı (Start, Center, End, Fill).\n" +
						"• VerticalOptions: (LayoutOptions) Dikeyde nasıl hizalanacağı (Start, Center, End, Fill).\n" +
						"• BackgroundColor: (Color) Kontrolün arka plan rengi.\n" +
						"• Opacity: (double) Kontrolün şeffaflığı (0.0 - 1.0 arası).\n" +
						"• Rotation: (double) Kontrolün kaç derece döndürüleceği (0-360).\n" +
						"• Scale: (double) Kontrolün ne kadar büyütüleceği (1 = normal, 2 = 2 katı)."
				},

                // --- LAYOUTS (YERLEŞİM ARAÇLARI) ---
                new StudioTerim
				{
					Terim = "VerticalStackLayout",
					Turkce = "Dikey Yığın Düzeni",
					Tanim = "İçine konulan elemanları (Children) alt alta (dikey olarak) dizen en temel yerleşim aracıdır.",
					OrnekOzellikler =
						"• Children: (IList<IView>) İçine eklenecek kontroller.\n" +
						"• Spacing: (double) İçindeki elemanlar arasındaki boşluk."
				},
				new StudioTerim
				{
					Terim = "HorizontalStackLayout",
					Turkce = "Yatay Yığın Düzeni",
					Tanim = "İçine konulan elemanları (Children) yan yana (yatay olarak) dizen yerleşim aracıdır.",
					OrnekOzellikler =
						"• Children: (IList<IView>) İçine eklenecek kontroller.\n" +
						"• Spacing: (double) İçindeki elemanlar arasındaki boşluk."
				},
				new StudioTerim
				{
					Terim = "StackLayout (Eski)",
					Turkce = "Yığın Düzeni",
					Tanim = "Vertical ve HorizontalStackLayout'un eski versiyonu. Yönünü 'Orientation' ile alır.",
					OrnekOzellikler =
						"• Orientation: (StackOrientation) Yönü (Vertical veya Horizontal).\n" +
						"• Spacing: (double) Elemanlar arası boşluk."
				},
				new StudioTerim
				{
					Terim = "Grid",
					Turkce = "Izgara Düzeni",
					Tanim = "Elemanları satır ve sütunlara (Excel tablosu gibi) yerleştirmek için kullanılan güçlü bir 'layout' aracıdır. Karmaşık tasarımlar için idealdir.",
					OrnekOzellikler =
						"• RowDefinitions: (RowDefinitionCollection) Satırların yüksekliklerini belirler ('*', 'Auto', '100').\n" +
						"• ColumnDefinitions: (ColumnDefinitionCollection) Sütunların genişliklerini belirler ('*', 'Auto', '100').\n" +
						"• RowSpacing: (double) Satırlar arası boşluk.\n" +
						"• ColumnSpacing: (double) Sütunlar arası boşluk.\n" +
						"• Grid.Row (Attached): Elemanın hangi satırda olacağı (0'dan başlar).\n" +
						"• Grid.Column (Attached): Elemanın hangi sütunda olacağı (0'dan başlar).\n" +
						"• Grid.RowSpan (Attached): Elemanın dikeyde kaç satır kaplayacağı.\n" +
						"• Grid.ColumnSpan (Attached): Elemanın yatayda kaç sütun kaplayacağı."
				},
				new StudioTerim
				{
					Terim = "ScrollView",
					Turkce = "Kaydırma Görünümü",
					Tanim = "İçeriği ekrana sığmadığında (genellikle tek bir Layout konur) dikey veya yatay kaydırma çubuğu çıkmasını sağlar.",
					OrnekOzellikler =
						"• Content: (View) İçine konulacak tek eleman (genellikle bir StackLayout veya Grid).\n" +
						"• Orientation: (ScrollOrientation) Kaydırma yönü (Vertical, Horizontal, Both).\n" +
						"• VerticalScrollBarVisibility / HorizontalScrollBarVisibility: (ScrollBarVisibility) Kaydırma çubuğu görünürlüğü (Default, Always, Never)."
				},
				new StudioTerim
				{
					Terim = "Frame",
					Turkce = "Çerçeve",
					Tanim = "İçindeki içeriği (Content) görsel olarak bir çerçeve içine almak için kullanılır. Köşelerini yuvarlayabilir, gölge verebilirsiniz.",
					OrnekOzellikler =
						"• Content: (View) İçine konulacak tek eleman.\n" +
						"• CornerRadius: (float) Kenar yuvarlaklığı.\n" +
						"• HasShadow: (bool) Gölgelendirme olsun mu?\n" +
						"• BorderColor: (Color) Çerçeve kenar çizgisi rengi."
				},
				new StudioTerim
				{
					Terim = "ContentPage",
					Turkce = "İçerik Sayfası",
					Tanim = "Uygulamanızdaki tek bir 'ekranı' temsil eden temel sayfa tipidir. İçine genellikle bir layout konulur.",
					OrnekOzellikler =
						"• Title: (string) Sayfanın başlığı (Navigasyon çubuğunda görünür).\n" +
						"• Content: (View) Sayfanın ana içeriği (Genellikle bir Layout)."
				},
				new StudioTerim
				{
					Terim = "TabbedPage",
					Turkce = "Sekmeli Sayfa",
					Tanim = "Birden fazla sayfayı sekmeler halinde bir araya getiren sayfa tipidir. (Bu uygulamada AnaSekmeSayfasi olarak kullandık!)",
					OrnekOzellikler =
						"• Children: (IList<Page>) Sekme olarak eklenecek sayfalar listesi.\n" +
						"• CurrentPage: (Page) O anda seçili olan sayfa.\n" +
						"• BarBackgroundColor: (Color) Sekme çubuğunun arka plan rengi.\n" +
						"• BarTextColor: (Color) Sekme çubuğundaki yazı rengi."
				},
				new StudioTerim
				{
					Terim = "NavigationPage",
					Turkce = "Navigasyon Sayfası",
					Tanim = "Sayfalar arasında ileri/geri geçiş yapmayı (Push/Pop) sağlayan bir konteyner. Üste bir başlık çubuğu ekler.",
					OrnekOzellikler =
						"• RootPage: (Page) Gösterilecek ilk sayfa.\n" +
						"• BarBackgroundColor: (Color) Üst navigasyon çubuğunun rengi.\n" +
						"• BarTextColor: (Color) Üst çubuktaki yazı rengi.\n" +
						"• HasBackButton: (bool) Geri tuşu görünsün mü?\n" +
						"• Navigation.PushAsync() (Metot): Yeni sayfa açar.\n" +
						"• Navigation.PopAsync() (Metot): Geri döner."
				},

                // --- TEMEL KONTROLLER (VERİ GÖSTERİMİ) ---
                new StudioTerim
				{
					Terim = "Label",
					Turkce = "Etiket",
					Tanim = "Ekranda statik (değişmeyen) bir metin göstermek için kullanılır.",
					OrnekOzellikler =
						"• Text: (string) Gösterilecek yazı.\n" +
						"• TextColor: (Color) Yazı rengi.\n" +
						"• FontSize: (double) Yazı boyutu.\n" +
						"• FontAttributes: (FontAttributes) Kalın (Bold), İtalik (Italic).\n" +
						"• FontFamily: (string) Yazı tipi ailesi (Örn: 'OpenSansRegular').\n" +
						"• TextDecorations: (TextDecorations) Altı çizgili (Underline), Üstü çizgili (Strikethrough).\n" +
						"• HorizontalTextAlignment: (TextAlignment) Metnin yatay hizalaması (Start, Center, End).\n" +
						"• VerticalTextAlignment: (TextAlignment) Metnin dikey hizalaması (Start, Center, End).\n" +
						"• LineBreakMode: (LineBreakMode) Satır sonu sığmazsa ne yapılacağı (NoWrap, WordWrap, CharacterWrap, TruncateHead, TruncateTail, TruncateMiddle)."
				},
				new StudioTerim
				{
					Terim = "Image",
					Turkce = "Resim",
					Tanim = "Uygulamada bir resim (PNG, JPG) göstermek için kullanılır. (Resimler 'Resources/Images' klasöründe olmalı)",
					OrnekOzellikler =
						"• Source: (ImageSource) Gösterilecek resmin kaynağı (Dosya adı, URL veya 'dotnet_bot.png').\n" +
						"• Aspect: (Aspect) Resmin çerçeveye nasıl sığdırılacağı (AspectFit, AspectFill, Fill).\n" +
						"• IsAnimationPlaying: (bool) .gif gibi animasyonlu resimleri oynatır."
				},
				new StudioTerim
				{
					Terim = "WebView",
					Turkce = "Web Görünümü",
					Tanim = "Uygulama içinde bir web tarayıcısı penceresi açar. Dışarıdan bir web sayfasını göstermek için kullanılır.",
					OrnekOzellikler =
						"• Source: (WebViewSource) Gösterilecek web adresi (URL) veya lokal HTML içeriği.\n" +
						"• CanGoBack / CanGoForward: (bool) Geri/İleri gidilip gidilemeyeceği.\n" +
						"• GoBack() / GoForward() (Metotlar): Geri/İleri gitme komutları."
				},
				new StudioTerim
				{
					Terim = "ActivityIndicator",
					Turkce = "Etkinlik Göstergesi",
					Tanim = "Arka planda bir işlem devam ederken (veri yükleniyor vb.), kullanıcının beklemesi gerektiğini gösteren dönen bir 'yükleniyor' ikonu.",
					OrnekOzellikler =
						"• IsRunning: (bool) Döner (True) veya durur (False).\n" +
						"• Color: (Color) İkonun rengi."
				},
				new StudioTerim
				{
					Terim = "ProgressBar",
					Turkce = "İlerleme Çubuğu",
					Tanim = "Bir işlemin tamamlanma yüzdesini (örn: dosya indirme) görsel olarak göstermek için kullanılır.",
					OrnekOzellikler =
						"• Progress: (double) İlerleme değeri (0.0 ile 1.0 arası).\n" +
						"• ProgressColor: (Color) İlerleme çubuğunun dolan kısmının rengi."
				},

                // --- ETKİLEŞİMLİ KONTROLLER (VERİ GİRİŞİ) ---
                new StudioTerim
				{
					Terim = "Button",
					Turkce = "Düğme",
					Tanim = "Kullanıcının tıklayarak bir eylemi (event) tetiklemesi için kullanılır.",
					OrnekOzellikler =
						"• Text: (string) Düğme üzerindeki yazı.\n" +
						"• TextColor: (Color) Yazı rengi.\n" +
						"• BackgroundColor: (Color) Düğme arka plan rengi.\n" +
						"• ImageSource: (ImageSource) Düğme üzerinde (genellikle yazının solunda) gösterilecek ikon.\n" +
						"• CornerRadius: (int) Kenar yuvarlaklığı.\n" +
						"• BorderColor: (Color) Kenar çizgisi rengi.\n" +
						"• BorderWidth: (double) Kenar çizgisi kalınlığı.\n" +
						"• Clicked: (Event) Tıklanma olayı.\n" +
						"• Pressed: (Event) Basılma anı olayı.\n" +
						"• Released: (Event) Bırakılma anı olayı."
				},
				new StudioTerim
				{
					Terim = "Entry",
					Turkce = "Giriş Kutusu",
					Tanim = "Kullanıcıdan tek satırlık bir metin (örn: kullanıcı adı, şifre, arama) almak için kullanılır.",
					OrnekOzellikler =
						"• Text: (string) İçindeki yazı (programatik olarak erişilir ve 'Binding' yapılır).\n" +
						"• Placeholder: (string) İçerik boşken görünen silik yazı.\n" +
						"• IsPassword: (bool) 'True' yapılırsa şifre (***) olarak gizler.\n" +
						"• Keyboard: (Keyboard) Klavye tipi (Default, Text, Numeric, Email, Phone, Url).\n" +
						"• MaxLength: (int) Girilebilecek maksimum karakter sayısı.\n" +
						"• TextColor: (Color) Yazı rengi.\n" +
						"• PlaceholderColor: (Color) Silik yazının rengi.\n" +
						"• IsReadOnly: (bool) Sadece okunabilir mi (yazılamaz)?\n" +
						"• TextChanged: (Event) Metin değiştikçe tetiklenen olay."
				},
				new StudioTerim
				{
					Terim = "Editor",
					Turkce = "Çok Satırlı Düzenleyici",
					Tanim = "Kullanıcıdan 'Entry' gibi ama çok satırlı metin (örn: açıklama, not) almak için kullanılır.",
					OrnekOzellikler =
						"• Text: (string) İçindeki yazı.\n" +
						"• Placeholder: (string) İçerik boşken görünen silik yazı.\n" +
						"• AutoSize: (EditorAutoSizeOption) Yazdıkça otomatik büyümesini sağlar (Disabled, TextChanges).\n" +
						"• MaxLength: (int) Maksimum karakter sayısı.\n" +
						"• IsReadOnly: (bool) Sadece okunabilir mi?\n" +
						"• TextChanged: (Event) Metin değiştikçe tetiklenir."
				},
				new StudioTerim
				{
					Terim = "SearchBar",
					Turkce = "Arama Çubuğu",
					Tanim = "Arama yapmak için optimize edilmiş bir 'Entry' kutusudur. Genellikle bir 'CollectionView' ile birlikte kullanılır.",
					OrnekOzellikler =
						"• Text: (string) Arama kutusundaki metin.\n" +
						"• Placeholder: (string) Silik yazı.\n" +
						"• SearchCommand: (ICommand) Arama tuşuna basıldığında tetiklenen komut (MVVM için).\n" +
						"• TextChanged: (Event) Metin değiştikçe tetiklenir."
				},
				new StudioTerim
				{
					Terim = "Switch",
					Turkce = "Anahtar (Aç/Kapat)",
					Tanim = "Kullanıcıya 'Açık' (On) veya 'Kapalı' (Off) olmak üzere iki durumlu bir seçim sunar. (true/false)",
					OrnekOzellikler =
						"• IsToggled: (bool) Anahtarın durumu (true=Açık, false=Kapalı).\n" +
						"• OnColor: (Color) Anahtar 'Açık' durumdaykenki rengi.\n" +
						"• ThumbColor: (Color) Sürüklenen düğmenin rengi.\n" +
						"• Toggled: (Event) Durumu değiştiğinde tetiklenir."
				},
				new StudioTerim
				{
					Terim = "CheckBox",
					Turkce = "Onay Kutusu",
					Tanim = "Kullanıcının bir seçeneği 'işaretlemesi' (checked) veya 'işaretini kaldırması' (unchecked) için kullanılır.",
					OrnekOzellikler =
						"• IsChecked: (bool) Kutunun durumu (true=İşaretli, false=İşaretsiz).\n" +
						"• Color: (Color) Onay kutusunun rengi.\n" +
						"• CheckedChanged: (Event) Durumu değiştiğinde tetiklenir."
				},
				new StudioTerim
				{
					Terim = "RadioButton",
					Turkce = "Radyo Düğmesi",
					Tanim = "Kullanıcının bir grup (GroupName) içindeki seçeneklerden SADECE BİRİNİ seçmesini sağlar.",
					OrnekOzellikler =
						"• IsChecked: (bool) Seçili olup olmadığı.\n" +
						"• Content: (object) Yanında gösterilecek metin veya başka bir kontrol.\n" +
						"• GroupName: (string) (En Önemli) Hangi gruba ait olduğu. Aynı gruptakilerden sadece biri seçilebilir.\n" +
						"• CheckedChanged: (Event) Durumu değiştiğinde tetiklenir."
				},
				new StudioTerim
				{
					Terim = "Slider",
					Turkce = "Kaydırıcı",
					Tanim = "Kullanıcının bir minimum ve maksimum değer arasında bir değer seçmesi için sürükleyebileceği bir çubuk.",
					OrnekOzellikler =
						"• Minimum: (double) Alabileceği en düşük değer (varsayılan 0).\n" +
						"• Maximum: (double) Alabileceği en yüksek değer (varsayılan 1).\n" +
						"• Value: (double) O anki seçili değer.\n" +
						"• MinTrackColor: (Color) Kaydırıcının sol (minimum) tarafının rengi.\n" +
						"• MaxTrackColor: (Color) Kaydırıcının sağ (maksimum) tarafının rengi.\n" +
						"• ThumbColor: (Color) Sürüklenen düğmenin rengi.\n" +
						"• ValueChanged: (Event) Değer değiştikçe tetiklenir."
				},
				new StudioTerim
				{
					Terim = "DatePicker",
					Turkce = "Tarih Seçici",
					Tanim = "Platforma özel bir diyalog penceresi açarak kullanıcının bir tarih seçmesini sağlar.",
					OrnekOzellikler =
						"• Date: (DateTime) O an seçili olan tarih.\n" +
						"• MinimumDate: (DateTime) Seçilebilecek en eski tarih.\n" +
						"• MaximumDate: (DateTime) Seçilebilecek en ileri tarih.\n" +
						"• Format: (string) Tarihin nasıl gösterileceği (Örn: 'd' -> 15.11.2025).\n" +
						"• DateSelected: (Event) Tarih seçildiğinde tetiklenir."
				},
				new StudioTerim
				{
					Terim = "TimePicker",
					Turkce = "Saat Seçici",
					Tanim = "Platforma özel bir diyalog penceresi açarak kullanıcının bir saat seçmesini sağlar.",
					OrnekOzellikler =
						"• Time: (TimeSpan) O an seçili olan saat.\n" +
						"• Format: (string) Saatin nasıl gösterileceği (Örn: 'HH:mm').\n" +
						"• TimeSelected: (Event) Saat seçildiğinde tetiklenir."
				},

                // --- LİSTE GÖRÜNÜMLERİ ---
                new StudioTerim
				{
					Terim = "CollectionView",
					Turkce = "Koleksiyon Görünümü",
					Tanim = "Bir listedeki (List<T>) verileri esnek bir şekilde ekranda satır satır veya grid şeklinde göstermek için kullanılan güçlü liste aracı.",
					OrnekOzellikler =
						"• ItemsSource: (IEnumerable) Gösterilecek veri kaynağı (Örn: List<KonuDetay>).\n" +
						"• ItemTemplate: (DataTemplate) Her bir satırın nasıl görüneceğinin şablonu.\n" +
						"• SelectionMode: (SelectionMode) Tıklanabilirlik (Single, Multiple, None).\n" +
						"• SelectionChanged: (Event) Tıklanma olayı (Event).\n" +
						"• SelectedItem: (object) O an seçili olan nesne.\n" +
						"• ItemsLayout: (IItemsLayout) Listenin yönü (Vertical, Horizontal) ve tipi (Linear, Grid).\n" +
						"• EmptyView: (object) 'ItemsSource' boş geldiğinde gösterilecek yazı veya kontrol."
				},
				new StudioTerim
				{
					Terim = "ListView (Eski)",
					Turkce = "Liste Görünümü",
					Tanim = "CollectionView'ın eski ve daha az performanslı versiyonu. Genellikle CollectionView tercih edilir.",
					OrnekOzellikler =
						"• ItemsSource: (IEnumerable) Veri kaynağı.\n" +
						"• ItemTemplate: (DataTemplate) Satır şablonu.\n" +
						"• HasUnevenRows: (bool) Satır yükseklikleri farklı olabilir mi?\n" +
						"• SeparatorColor: (Color) Satırlar arası ayırıcı çizginin rengi.\n" +
						"• ItemSelected: (Event) Satır seçildiğinde tetiklenir."
				},
				new StudioTerim
			{
				Terim = "NuGet Paketi Nedir?",
				Turkce = "Hazır Kütüphane",
				Tanim = "Projenize dışarıdan eklediğiniz hazır kod paketleridir. Özel bir işi (veritabanı, API bağlantısı, PDF oluşturma) yapmak için sıfırdan kod yazmak yerine bu hazır kütüphaneleri kullanırsınız.",
				OrnekOzellikler = "• Nasıl Eklenir?: Projeye Sağ Tık -> 'Manage NuGet Packages...'\n" +
								 "• Neden Kullanılır?: Zaman kazanmak, performansı artırmak ve kanıtlanmış çözümleri kullanmak için."
			},
			new StudioTerim
			{
				Terim = "Microsoft.EntityFrameworkCore",
				Turkce = "Entity Framework Core (EF Core)",
				Tanim = "Veritabanı işlemleri (ORM) için kullanılır. SQL sorguları yazmak yerine C# (LINQ) kullanarak veritabanına (SQLite, SQL Server) bağlanmanızı, veri eklemenizi, silmenizi ve güncellemenizi sağlar.",
				OrnekOzellikler = "• Temel Bileşenler: DbContext, DbSet<T>, Migrations\n" +
								 "• Ne Zaman Eklenir?: Uygulamada lokal veya uzak bir veritabanı kullanılacaksa."
			},
			new StudioTerim
			{
				Terim = "CommunityToolkit.Maui",
				Turkce = "MAUI Topluluk Araç Seti",
				Tanim = ".NET MAUI'nin çekirdeğinde olmayan, topluluk tarafından geliştirilen harika arayüz (UI) bileşenleri ve yardımcıları sağlar. (Şiddetle tavsiye edilir)",
				OrnekOzellikler = "• Popup: Ekrana açılan küçük pencereler.\n" +
								 "• Toast / Snackbar: Ekranın altında çıkan kısa bilgilendirme mesajları.\n" +
								 "• Behaviors: Kontrollere ekstra davranışlar ekler (Örn: 'Sadece sayı gir' kuralı).\n" +
								 "• Converters: Veriyi arayüzde farklı göstermek için kullanılır (Örn: 'true' ise 'Yeşil', 'false' ise 'Kırmızı' göster)."
			},
			new StudioTerim
			{
				Terim = "Refit",
				Turkce = "Refit (API İstemcisi)",
				Tanim = "Uygulamanızın internetteki bir Web API'sine (Sunucuya) bağlanıp veri çekmesini (GET, POST) aşırı derecede basitleştiren bir kütüphanedir.",
				OrnekOzellikler = "• Nasıl Çalışır?: Sadece bir C# 'interface' tanımlarsınız, Refit gerisini halleder.\n" +
								 "• Ne Zaman Eklenir?: Hava durumu, haberler, 'Ne Pişirsem?' API'si gibi bir sunucudan veri çekmeniz gerektiğinde."
			},
			new StudioTerim
			{
				Terim = "Newtonsoft.Json (Json.NET)",
				Turkce = "JSON Kütüphanesi",
				Tanim = "API'lerden gelen JSON formatındaki metin verisini ('{ \"Ad\": \"Ali\" }') C# nesnelerine (class) veya C# nesnelerini JSON'a dönüştürmek için en çok kullanılan kütüphanedir.",
				OrnekOzellikler = "• JsonConvert.SerializeObject(): C# Nesnesini -> JSON Metnine çevirir.\n" +
								 "• JsonConvert.DeserializeObject<T>(): JSON Metnini -> C# Nesnesine çevirir."
			},
			new StudioTerim
			{
				Terim = "AutoMapper",
				Turkce = "Otomatik Eşleştirici",
				Tanim = "Bir C# nesnesinin özelliklerini, başka bir C# nesnesine (Örn: Veritabanı modelini Arayüz modeline) otomatik olarak atamak için kullanılır. Manuel atama (user.Ad = dto.Ad) yükünden kurtarır.",
				OrnekOzellikler = "• mapper.Map<HedefTip>(kaynakNesne): Tek satırda eşleştirme yapar.\n" +
								 "• Ne Zaman Eklenir?: Büyük projelerde, modeller arası veri transferi çok fazla olduğunda."
			},
			new StudioTerim
			{
				Terim = "FluentValidation",
				Turkce = "Akıcı Doğrulama",
				Tanim = "Kullanıcıdan alınan verinin (Örn: kayıt formu) geçerli olup olmadığını kontrol etmek için 'if' blokları yerine zincirleme, akıcı kurallar yazmanızı sağlar.",
				OrnekOzellikler = "• Kural Örneği: 'RuleFor(x => x.Sifre).MinimumLength(8).NotEmpty();'\n" +
								 "• Ne Zaman Eklenir?: Karmaşık formlarda veri doğrulaması gerektiğinde."
			}

            // --- KÜTÜPHANELER BÖLÜMÜ BİTTİ ---


			};

		}
	}
}