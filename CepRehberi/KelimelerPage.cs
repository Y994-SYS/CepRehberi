using CepRehberi.Models;
using CepRehberi.Services;
using System.Collections.Generic;
using CepRehberi.Converters;
using CommunityToolkit.Maui.Extensions; // <-- this.ShowPopupAsync için
using CommunityToolkit.Maui.Views;      // <-- Popup için

namespace CepRehberi
{
	public class KelimelerPage : ContentPage
	{
		private readonly VeriYonetimiServisi _veriServisi;
		private List<Kelime> _tumKelimeler;
		private CollectionView collectionView;

		public KelimelerPage(VeriYonetimiServisi veriServisi)
		{
			_veriServisi = veriServisi;
			Title = "Sözlük";
			BackgroundColor = Color.FromArgb("#f0f0f0");
			this.Padding = new Thickness(5);

			SetupUI();
		}

		// --- ARAYÜZ KURULUMU (Aynen Korundu) ---
		private void SetupUI()
		{
			collectionView = new CollectionView();

			collectionView.ItemTemplate = new DataTemplate(() =>
			{
				// --- İkon ---
				var iconLabel = new Label
				{
					FontSize = 32,
					VerticalOptions = LayoutOptions.Center,
					HorizontalOptions = LayoutOptions.Center,
					WidthRequest = 50
				};
				iconLabel.SetBinding(Label.TextProperty, new Binding("Kategori", converter: new KategoriToIconConverter()));

				// --- Yazılar ---
				var ingilizceLabel = new Label
				{
					FontSize = 18,
					FontAttributes = FontAttributes.Bold,
					TextColor = Colors.Black
				};
				ingilizceLabel.SetBinding(Label.TextProperty, "Ingilizce");

				var turkceLabel = new Label
				{
					FontSize = 15,
					TextColor = Color.FromArgb("#005ccc")
				};
				turkceLabel.SetBinding(Label.TextProperty, "Turkce");

				var kategoriLabel = new Label
				{
					FontSize = 12,
					TextColor = Colors.Gray
				};
				kategoriLabel.SetBinding(Label.TextProperty, "Kategori");

				var textLayout = new VerticalStackLayout
				{
					Spacing = 2,
					VerticalOptions = LayoutOptions.Center,
					Children = { ingilizceLabel, turkceLabel, kategoriLabel }
				};

				// Sol taraf (İkon + Yazılar)
				var contentLayout = new HorizontalStackLayout
				{
					Spacing = 15,
					Children = { iconLabel, textLayout }
				};

				// --- YILDIZ İKONU ---
				var favoriIconLabel = new Label
				{
					FontSize = 28,
					VerticalOptions = LayoutOptions.Center,
					HorizontalOptions = LayoutOptions.Center
				};
				favoriIconLabel.SetBinding(Label.TextProperty, new Binding("FavoriMi", converter: new BoolToStarIconConverter()));

				// --- TIKLAMA ALANLARI ---

				// 1. Detay Tıklaması (Kelimeye tıklandığında)
				var detayTapGesture = new TapGestureRecognizer();
				detayTapGesture.Tapped += OnDetayTapped;
				detayTapGesture.SetBinding(TapGestureRecognizer.CommandParameterProperty, new Binding("."));
				contentLayout.GestureRecognizers.Add(detayTapGesture);

				// 2. Favori Tıklaması (Yıldıza tıklandığında)
				var favoriContainer = new ContentView
				{
					Content = favoriIconLabel,
					Padding = new Thickness(10),
					HorizontalOptions = LayoutOptions.End,
					VerticalOptions = LayoutOptions.Fill
				};

				var favoriTapGesture = new TapGestureRecognizer();
				favoriTapGesture.Tapped += OnFavoriTapped;
				favoriTapGesture.SetBinding(TapGestureRecognizer.CommandParameterProperty, new Binding("."));

				favoriContainer.GestureRecognizers.Add(favoriTapGesture);

				// --- GRID DÜZENİ ---
				var cardLayout = new Grid
				{
					ColumnDefinitions = new ColumnDefinitionCollection
					{
						new ColumnDefinition(GridLength.Star),
						new ColumnDefinition(GridLength.Auto)
					},
					Padding = new Thickness(10, 15),
				};

				cardLayout.Add(contentLayout, 0);
				cardLayout.Add(favoriContainer, 1);

				var frame = new Frame
				{
					Content = cardLayout,
					CornerRadius = 8,
					Padding = 0,
					Margin = new Thickness(5, 5),
					HasShadow = true,
					BackgroundColor = Colors.White,
					BorderColor = Colors.Transparent
				};

				return frame;
			});

			Content = collectionView;
		}

		// --- TIKLAMA METOTLARI (GÜNCELLENDİ) ---

		// =================================================================
		// ★★★ DÜZELTİLEN KISIM BURASI ★★★
		// Artık 'BilgiPopup' yerine 'KelimePopup' kullanıyoruz.
		// =================================================================
		private async void OnDetayTapped(object sender, TappedEventArgs e)
		{
			// Tıklanan veriyi 'Kelime' olarak al
			var secilenKelime = e.Parameter as Kelime;

			if (secilenKelime == null) return;

			// ★★★ DOĞRU POPUP ÇAĞRISI ★★★
			// Artık StudioTerim'e dönüştürmeye gerek YOK.
			// KelimePopup zaten doğrudan 'Kelime' nesnesi ile çalışıyor.
			var popup = new KelimePopup(secilenKelime);

			// Popup'ı göster
			await this.ShowPopupAsync(popup);
		}

		// --- YILDIZ TIKLAMASI (Değişiklik yok) ---
		private async void OnFavoriTapped(object sender, TappedEventArgs e)
		{
			var kelime = e.Parameter as Kelime;
			if (kelime == null) return;

			// 1. ANLIK GÜNCELLEME:
			kelime.FavoriMi = !kelime.FavoriMi;

			// 2. KALICI KAYIT:
			await _veriServisi.KaydetKelimelerAsync(_tumKelimeler);
		}

		// --- VERİ YÜKLEME ---
		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadDataAsync();
		}

		private async Task LoadDataAsync()
		{
			_tumKelimeler = await _veriServisi.GetKelimelerAsync();
			collectionView.ItemsSource = _tumKelimeler;
		}
	}
}