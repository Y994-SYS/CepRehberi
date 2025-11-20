// YENİ DOSYA: BilgiPopup.cs
using CommunityToolkit.Maui.Views;
using CepRehberi.Models; // StudioTerim modelinizi kullanmak için
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	// Popup sınıfından miras alıyoruz
	public class BilgiPopup : Popup
	{
		// Dışarıdan gelen veriyi tutmak için
		private readonly StudioTerim _terim;

		// Yapıcı metot (constructor), 'StudioTerim' alacak
		public BilgiPopup(StudioTerim terim)
		{
			_terim = terim;

			// Popup'ın ayarları
			Color = Colors.Transparent; // Arka planı tamamen şeffaf yap
			CanBeDismissedByTappingOutsideOfPopup = true; // Dışarı tıklayınca kapat

			// Popup'ın içeriğini oluştur
			SetupPopupUI();
		}

		private void SetupPopupUI()
		{
			// --- Başlık ---
			var baslikLabel = new Label
			{
				Text = _terim.Terim,
				FontSize = 22,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#333"),
				HorizontalTextAlignment = TextAlignment.Center
			};

			// --- Ayıraç ---
			var separator = new BoxView
			{
				HeightRequest = 1,
				Color = Colors.LightGray,
				Margin = new Thickness(0, 10)
			};

			// --- Tanım (Büyük Font) ---
			var tanimLabel = new Label
			{
				Text = _terim.Tanim,
				FontSize = 17,
				TextColor = Colors.DarkSlateGray,
				HorizontalTextAlignment = TextAlignment.Start
			};

			// --- Örnek Özellikler Başlığı (Varsa) ---
			var ornekBaslikLabel = new Label
			{
				Text = "Önemli Özellikler:",
				FontSize = 18,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#8E24AA"),
				IsVisible = !string.IsNullOrWhiteSpace(_terim.OrnekOzellikler), // Sadece doluysa göster
				Margin = new Thickness(0, 15, 0, 5)
			};

			// --- Örnek Özellikler (Varsa) ---
			var ornekLabel = new Label
			{
				Text = _terim.OrnekOzellikler,
				FontSize = 16,
				TextColor = Colors.DarkSlateGray,
				IsVisible = ornekBaslikLabel.IsVisible // Başlıkla aynı görünürlük
			};

			// --- Kapatma Düğmesi ---
			var kapatButton = new Button
			{
				Text = "Anladım",
				BackgroundColor = Color.FromArgb("#8E24AA"),
				TextColor = Colors.White,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 20,
				Margin = new Thickness(0, 25, 0, 0)
			};

			kapatButton.Clicked += (s, e) => Close();


			// --- Ana Çerçeve (Tüm içeriği tutan OVAL kart) ---
			Content = new Frame
			{
				CornerRadius = 15,
				Padding = 0, // ★★★ GÜNCELLEME: Padding'i ScrollView'a taşıyoruz
				BackgroundColor = Colors.White,
				HasShadow = true,
				BorderColor = Colors.LightGray,
				Margin = new Thickness(20),

				// ★★★ EKLENTİ: Maksimum yükseklik
				HeightRequest = DeviceDisplay.Current.MainDisplayInfo.Height * 0.75,
				VerticalOptions = LayoutOptions.Center,

				// ★★★ EKLENTİ: ScrollView ★★★
				Content = new ScrollView
				{
					Padding = 20, // ★★★ GÜNCELLEME: Asıl iç boşluk burada
					Content = new VerticalStackLayout
					{
						Spacing = 10,
						Children =
						{
							baslikLabel,
							separator,
							tanimLabel,
							ornekBaslikLabel,
							ornekLabel,
							kapatButton
						}
					}
				}
			};
		}
	}
}