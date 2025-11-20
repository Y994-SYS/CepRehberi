// YENİ DOSYA: KonuPopup.cs
using CepRehberi.Models;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	// Popup sınıfından miras alıyoruz
	public class KonuPopup : Popup
	{
		// Dışarıdan gelen 'KonuDetay' verisini tutmak için
		private readonly KonuDetay _konu;

		// Yapıcı metot (constructor), 'KonuDetay' alacak
		public KonuPopup(KonuDetay konu)
		{
			_konu = konu;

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
				Text = _konu.Baslik, // Veriyi modelden al
				FontSize = 22,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#333"),
				HorizontalTextAlignment = TextAlignment.Start
			};

			// ★★★ 1. EKLENTİ: OKUNUŞ LABEL'I ★★★
			var okunusLabel = new Label
			{
				Text = $"({_konu.Okunus})", // Veriyi modelden al
				FontSize = 16,
				FontAttributes = FontAttributes.Italic, // İtalik olsun
				TextColor = Colors.Gray, // Daha soluk bir renk
				HorizontalTextAlignment = TextAlignment.Start,
				Margin = new Thickness(0, -5, 0, 5), // Başlığa biraz yaklaşsın
													 // Sadece Okunus varsa göster
				IsVisible = !string.IsNullOrWhiteSpace(_konu.Okunus)
			};

			// --- Ayıraç ---
			var separator = new BoxView
			{
				HeightRequest = 1,
				Color = Colors.LightGray,
				Margin = new Thickness(0, 10)
			};

			// --- Açıklama (Tanım) ---
			var tanimLabel = new Label
			{
				Text = _konu.Tanim, // Veriyi modelden al
				FontSize = 16,
				TextColor = Colors.DarkSlateGray,
				HorizontalTextAlignment = TextAlignment.Start
			};

			// --- Kod Bloğu (Siyah Arka Planlı) ---
			var kodLabel = new Label
			{
				Text = _konu.OrnekKod, // Veriyi modelden al
				FontSize = 14,
				TextColor = Colors.White,
				BackgroundColor = Color.FromArgb("#2E2E2E"), // Koyu arka plan
				Padding = new Thickness(15),
				// ★★★ 2. EKLENTİ: FONT TAVSİYESİ ★★★
				FontFamily = "monospace", // "Consolas" yerine daha güvenli
				Margin = new Thickness(0, 15, 0, 0),
				// Sadece ÖrnekKod varsa göster
				IsVisible = !string.IsNullOrWhiteSpace(_konu.OrnekKod)
			};

			// --- Kapatma Düğmesi ---
			var kapatButton = new Button
			{
				Text = "Anladım",
				BackgroundColor = Color.FromArgb("#8E24AA"), // Mor düğme
				TextColor = Colors.White,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 20,
				Margin = new Thickness(0, 25, 0, 0)
			};

			// Düğmeye tıklayınca popup'ı kapat
			kapatButton.Clicked += (s, e) => Close();


			// --- Ana Çerçeve (Tüm içeriği tutan OVAL kart) ---
			Content = new Frame
			{
				CornerRadius = 15,
				Padding = 0,
				BackgroundColor = Colors.White,
				HasShadow = true,
				BorderColor = Colors.LightGray,
				Margin = new Thickness(20),
				HeightRequest = DeviceDisplay.Current.MainDisplayInfo.Height * 0.75,
				VerticalOptions = LayoutOptions.Center,

				Content = new ScrollView
				{
					Padding = 20,
					Content = new VerticalStackLayout
					{
						Spacing = 10,
						Children =
						{
							baslikLabel,
							okunusLabel, // ★★★ BURAYA EKLENDİ ★★★
							separator,
							tanimLabel,
							kodLabel,
							kapatButton
						}
					}
				}
			};
		}
	}
}