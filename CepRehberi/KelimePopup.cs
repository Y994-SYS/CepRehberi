// YENİ DOSYA: KelimePopup.cs
using CepRehberi.Models;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	// Popup sınıfından miras alıyoruz
	public class KelimePopup : Popup
	{
		// Dışarıdan gelen 'Kelime' verisini tutmak için
		private readonly Kelime _kelime;

		// Yapıcı metot (constructor), 'Kelime' alacak
		public KelimePopup(Kelime kelime)
		{
			_kelime = kelime;

			// Popup'ın ayarları
			Color = Colors.Transparent; // Arka planı tamamen şeffaf yap
			CanBeDismissedByTappingOutsideOfPopup = true; // Dışarı tıklayınca kapat

			// Popup'ın içeriğini oluştur
			SetupPopupUI();
		}

		private void SetupPopupUI()
		{
			// --- İngilizce Başlık ---
			var baslikLabel = new Label
			{
				Text = _kelime.Ingilizce,
				FontSize = 22,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#333"),
				HorizontalTextAlignment = TextAlignment.Start
			};

			// --- Okunuş ---
			var okunusLabel = new Label
			{
				Text = $"({_kelime.Okunus})",
				FontSize = 16,
				FontAttributes = FontAttributes.Italic,
				TextColor = Colors.Gray,
				HorizontalTextAlignment = TextAlignment.Start,
				Margin = new Thickness(0, -5, 0, 5), // Başlığa yakın
				IsVisible = !string.IsNullOrWhiteSpace(_kelime.Okunus)
			};

			// --- Türkçe Karşılığı ---
			var turkceLabel = new Label
			{
				Text = _kelime.Turkce,
				FontSize = 18,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#8E24AA"), // Mor renk
				HorizontalTextAlignment = TextAlignment.Start
			};

			// --- Ayıraç ---
			var separator = new BoxView
			{
				HeightRequest = 1,
				Color = Colors.LightGray,
				Margin = new Thickness(0, 10)
			};

			// --- Açıklama (Tanım) ---
			var aciklamaLabel = new Label
			{
				Text = _kelime.Aciklama,
				FontSize = 16,
				TextColor = Colors.DarkSlateGray,
				HorizontalTextAlignment = TextAlignment.Start
			};

			// --- Örnek Kod Bloğu ---
			var kodLabel = new Label
			{
				Text = _kelime.Ornek,
				FontSize = 14,
				TextColor = Colors.White,
				BackgroundColor = Color.FromArgb("#2E2E2E"), // Koyu arka plan
				Padding = new Thickness(15),
				FontFamily = "monospace", // Güvenli font
				Margin = new Thickness(0, 15, 0, 0),
				IsVisible = !string.IsNullOrWhiteSpace(_kelime.Ornek)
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

			// --- Ana Çerçeve (ScrollView içeren) ---
			Content = new Frame
			{
				CornerRadius = 15,
				Padding = 0, // ScrollView'a taşıdık
				BackgroundColor = Colors.White,
				HasShadow = true,
				BorderColor = Colors.LightGray,
				Margin = new Thickness(20),
				HeightRequest = DeviceDisplay.Current.MainDisplayInfo.Height * 0.8, // %80 yükseklik
				VerticalOptions = LayoutOptions.Center,

				Content = new ScrollView
				{
					Padding = 20, // Asıl iç boşluk
					Content = new VerticalStackLayout
					{
						Spacing = 10,
						Children =
						{
							baslikLabel,
							okunusLabel,
							turkceLabel,
							separator,
							aciklamaLabel,
							kodLabel,
							kapatButton
						}
					}
				}
			};
		}
	}
}