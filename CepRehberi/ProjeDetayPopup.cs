using CepRehberi.Models;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	public class ProjeDetayPopup : Popup
	{
		private ProjeOneri _proje;

		public ProjeDetayPopup(ProjeOneri proje)
		{
			_proje = proje;

			// Popup arka planını şeffaf yapıyoruz ki Frame köşeleri yuvarlak görünsün
			Color = Colors.Transparent;

			// Popup dışına tıklayınca kapansın mı? Evet.
			CanBeDismissedByTappingOutsideOfPopup = true;

			SetupUI();
		}

		private void SetupUI()
		{
			// 1. Başlık
			var lblBaslik = new Label
			{
				Text = _proje.Baslik,
				FontSize = 22,
				FontAttributes = FontAttributes.Bold,
				TextColor = Colors.Black,
				HorizontalTextAlignment = TextAlignment.Center
			};

			// 2. Gerekli Araçlar (Null kontrolü eklendi: ?? "...")
			var lblAraclarBaslik = new Label
			{
				Text = "🛠️ Gerekli Araçlar & Form",
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#D81B60"),
				Margin = new Thickness(0, 15, 0, 0)
			};

			var lblAraclar = new Label
			{
				Text = _proje.GerekliAraclar ?? "Özel bir araç belirtilmedi.", // Hata önleyici kontrol 
				FontSize = 14,
				TextColor = Colors.DarkSlateGray
			};

			// 3. Kod Bloğu (Siyah Ekran)
			var lblKodBaslik = new Label
			{
				Text = "💻 C# Kod Mantığı",
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#1976D2"),
				Margin = new Thickness(0, 15, 0, 0)
			};

			var lblKod = new Label
			{
				Text = _proje.KodOrnegi ?? "// Kod örneği yok",
				FontSize = 12,
				FontFamily = "Monospace", // Kod fontu (varsa)
				TextColor = Color.FromArgb("#E0E0E0"),
				BackgroundColor = Color.FromArgb("#212121"), // Koyu editör rengi
				Padding = 10,
				LineBreakMode = LineBreakMode.WordWrap
			};

			// Kod bloğunun kenarlarını yumuşatalım
			var frameKod = new Frame
			{
				Padding = 0,
				CornerRadius = 5,
				BackgroundColor = Color.FromArgb("#212121"),
				Content = lblKod,
				HasShadow = false,
				Margin = new Thickness(0, 5, 0, 0)
			};

			// 4. Düzenle Butonu
			var btnDuzenle = new Button
			{
				Text = "✏️ Projeyi Düzenle",
				BackgroundColor = Color.FromArgb("#FF9800"), // Turuncu
				TextColor = Colors.White,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 8,
				Margin = new Thickness(0, 20, 0, 5)
			};

			btnDuzenle.Clicked += async (s, e) =>
			{
				Close(); // Önce Popup'ı kapat
						 // Kullanıcıya bilgi ver
				await Application.Current.MainPage.DisplayAlert("Düzenle", $"{_proje.Baslik} projesi düzenleme moduna alınıyor...", "Tamam");
			};

			// 5. Kapat Butonu
			var btnKapat = new Button
			{
				Text = "Kapat",
				BackgroundColor = Color.FromArgb("#757575"), // Gri
				TextColor = Colors.White,
				CornerRadius = 8
			};
			btnKapat.Clicked += (s, e) => Close();

			// --- ANA İÇERİK YAPISI ---
			Content = new Frame
			{
				CornerRadius = 20,
				Padding = 20,
				BackgroundColor = Colors.White,
				HasShadow = true,

				// ★★★ DÜZELTİLEN KISIM: Boyutlandırma ★★★
				// DeviceDisplay yerine sabit sınırlar kullanmak daha güvenlidir.
				VerticalOptions = LayoutOptions.Center,
				HorizontalOptions = LayoutOptions.Center,
				WidthRequest = 320,       // Standart popup genişliği
				MaximumHeightRequest = 600, // Çok uzun olursa kaydırma çubuğu çıksın

				Content = new ScrollView
				{
					Content = new VerticalStackLayout
					{
						Spacing = 8,
						Children =
						{
							lblBaslik,
							lblAraclarBaslik,
							lblAraclar,
							lblKodBaslik,
							frameKod, // Label yerine Frame içindeki Label'ı ekledik
                            btnDuzenle,
							btnKapat
						}
					}
				}
			};
		}
	}
}