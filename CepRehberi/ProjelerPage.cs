using CepRehberi.Models;
using CepRehberi.Services;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	public class ProjelerPage : ContentPage
	{
		private CollectionView _collectionView;
		private List<ProjeOneri> _projeler;

		public ProjelerPage()
		{
			Title = "Mini Projeler";
			BackgroundColor = Color.FromArgb("#F5F5F5");

			// Verileri Çek
			_projeler = ProjeServisi.GetProjeler();

			SetupUI();
		}

		private void SetupUI()
		{
			// --- 1. Ekle Butonu ---
			var btnEkle = new Button
			{
				Text = "➕ Yeni Proje Fikri Ekle",
				BackgroundColor = Color.FromArgb("#4CAF50"),
				TextColor = Colors.White,
				FontAttributes = FontAttributes.Bold,
				CornerRadius = 10,
				Margin = 10,
				HeightRequest = 50
			};
			btnEkle.Clicked += OnEkleClicked;

			// --- 2. Liste Tasarımı ---
			_collectionView = new CollectionView
			{
				ItemsSource = _projeler,
				SelectionMode = SelectionMode.None, // ★ DEĞİŞTİ: Seçimi kapattık, çünkü Tıklama (Tap) kullanacağız
				EmptyView = new Label { Text = "Liste boş...", HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center },

				ItemTemplate = new DataTemplate(() =>
				{
					// --- UI Elemanları ---
					var lblBaslik = new Label { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.Black };
					lblBaslik.SetBinding(Label.TextProperty, "Baslik");

					var lblSeviye = new Label { FontSize = 14, TextColor = Color.FromArgb("#666") };
					lblSeviye.SetBinding(Label.TextProperty, "Seviye");

					var lblTanim = new Label { FontSize = 13, TextColor = Colors.DarkGray, LineBreakMode = LineBreakMode.TailTruncation };
					lblTanim.SetBinding(Label.TextProperty, "Tanim");

					var stack = new VerticalStackLayout { Spacing = 5, Children = { lblBaslik, lblSeviye, lblTanim } };

					var frame = new Frame
					{
						CornerRadius = 12,
						Margin = new Thickness(10, 6),
						Padding = 15,
						BackgroundColor = Colors.White,
						BorderColor = Colors.Transparent,
						HasShadow = true,
						Content = stack
					};

					// ★★★ EN ÖNEMLİ KISIM: TIKLAMA ÖZELLİĞİ (GestureRecognizer) ★★★
					// Bu kod, Frame'i (kutuyu) tıklanabilir bir butona dönüştürür.
					var tapGesture = new TapGestureRecognizer();
					tapGesture.Tapped += async (s, e) =>
					{
						// Tıklanan kutunun içindeki veriyi (ProjeOneri) buluyoruz
						var senderFrame = (Frame)s;
						var secilenProje = (ProjeOneri)senderFrame.BindingContext;

						// Popup açma efekti (hafif opaklık değişimi)
						await senderFrame.FadeTo(0.5, 100);
						await senderFrame.FadeTo(1, 100);

						// Popup'ı aç
						var popup = new ProjeDetayPopup(secilenProje);
						await this.ShowPopupAsync(popup);
					};

					// Frame'e bu özelliği ekliyoruz
					frame.GestureRecognizers.Add(tapGesture);

					return frame;
				})
			};

			// --- Sayfa Düzeni ---
			var grid = new Grid
			{
				RowDefinitions = new RowDefinitionCollection
				{
					new RowDefinition(GridLength.Auto),
					new RowDefinition(GridLength.Star)
				}
			};

			grid.Add(btnEkle, 0, 0);
			grid.Add(_collectionView, 0, 1);

			Content = grid;
		}

		// --- Yeni Proje Ekleme Mantığı ---
		private async void OnEkleClicked(object sender, EventArgs e)
		{
			// 1. İsim İste
			string baslik = await DisplayPromptAsync("Yeni Proje", "Proje Adı:");
			if (string.IsNullOrWhiteSpace(baslik)) return;

			// 2. Seviye İste (Basitçe)
			string seviye = await DisplayActionSheet("Seviye Seçiniz:", "İptal", null, "Başlangıç", "Orta", "İleri");
			if (seviye == "İptal" || seviye == null) return;

			// 3. Geçici Verilerle Ekle (Çünkü detay girmek için özel sayfa lazım)
			var yeniProje = new ProjeOneri
			{
				Baslik = baslik,
				Seviye = seviye,
				Tanim = "Bu proje kullanıcı tarafından manuel eklendi. Detaylar daha sonra düzenlenebilir.",
				GerekliAraclar = "• Visual Studio\n• C# Bilgisi",
				KodOrnegi = "// Henüz kod eklenmedi.\n// 'Düzenle' butonunu kullanarak ekleyebilirsiniz."
			};

			_projeler.Add(yeniProje);

			// Listeyi yenile (Ekleme görünsün diye)
			_collectionView.ItemsSource = null;
			_collectionView.ItemsSource = _projeler;

			await DisplayAlert("Başarılı", "Proje listeye eklendi!", "Tamam");
		}
	}
}