using CepRehberi.Models;
using CepRehberi.Services;
using Microsoft.Maui.Controls.Shapes; // Border ve RoundRectangle için gerekli
using System.Collections.Generic;
using CommunityToolkit.Maui.Extensions; // <-- this.ShowPopupAsync için
using CommunityToolkit.Maui.Views;      // <-- Popup için

namespace CepRehberi
{
	public class KonularPage : ContentPage
	{
		private readonly VeriYonetimiServisi _veriServisi;
		private CollectionView collectionView;
		private List<KonuDetay> _tumKonular;

		public KonularPage(VeriYonetimiServisi veriServisi)
		{
			_veriServisi = veriServisi;
			Title = "C# Konuları";
			BackgroundColor = Color.FromArgb("#f0f0f0");
			this.Padding = new Thickness(10);

			SetupUI();
		}

		// --- SetupUI (ARAYÜZ) KISMINDA DEĞİŞİKLİK YOK ---
		private void SetupUI()
		{
			collectionView = new CollectionView
			{
				SelectionMode = SelectionMode.None
			};

			collectionView.ItemTemplate = new DataTemplate(() =>
			{
				var icon = new Image
				{
					Source = "icon_csharp_logo.png.jpg",
					WidthRequest = 30,
					HeightRequest = 30,
					VerticalOptions = LayoutOptions.Center
				};

				var baslikLabel = new Label
				{
					TextColor = Color.FromArgb("#333"),
					FontSize = 17,
					FontAttributes = FontAttributes.Bold,
					VerticalOptions = LayoutOptions.Center
				};
				baslikLabel.SetBinding(Label.TextProperty, "Baslik");

				var chevronIcon = new Image
				{
					Source = "icon_chevron_right.png.jpg",
					WidthRequest = 20,
					HeightRequest = 20,
					VerticalOptions = LayoutOptions.Center
				};

				var grid = new Grid
				{
					Padding = new Thickness(15, 10),
					ColumnSpacing = 10,
					ColumnDefinitions = new ColumnDefinitionCollection
					{
						new ColumnDefinition(GridLength.Auto),
						new ColumnDefinition(GridLength.Star),
						new ColumnDefinition(GridLength.Auto)
					}
				};
				grid.Add(icon, 0);
				grid.Add(baslikLabel, 1);
				grid.Add(chevronIcon, 2);

				var border = new Border
				{
					Content = grid,
					Padding = 0,
					Margin = new Thickness(5, 5),
					BackgroundColor = Colors.White,
					StrokeShape = new RoundRectangle
					{
						CornerRadius = new CornerRadius(10)
					},
					Shadow = new Shadow
					{
						Brush = Colors.Black,
						Opacity = 0.1f,
						Radius = 10,
						Offset = new Point(5, 5)
					},
					Stroke = Colors.LightGray,
					StrokeThickness = 0.5
				};

				var tapGesture = new TapGestureRecognizer();
				tapGesture.Tapped += OnKonuTapped; // <-- BU METODU GÜNCELLEDİK
				tapGesture.SetBinding(TapGestureRecognizer.CommandParameterProperty, ".");

				border.GestureRecognizers.Add(tapGesture);

				return border;
			});

			Content = collectionView;
		}

		// =================================================================
		// ★★★ GÜNCELLENEN METOT: OnKonuTapped ★★★
		// Artık sayfaya gitmek yerine (Navigation.PushAsync)
		// yeni oluşturduğumuz 'KonuPopup'ı gösteriyoruz.
		// =================================================================
		private async void OnKonuTapped(object sender, TappedEventArgs e)
		{
			var border = (Border)sender;

			// Animasyon (aynı kalır)
			await border.FadeTo(0.5, 100);
			await border.FadeTo(1.0, 100);

			var secilenKonu = e.Parameter as KonuDetay;
			if (secilenKonu == null) return;

			// 'KonuDetayPage'e gitmek YERİNE:
			// 1. Yeni 'KonuPopup'ı oluştur
			var popup = new KonuPopup(secilenKonu);

			// 2. Popup'ı göster
			await this.ShowPopupAsync(popup);

			// Eski 'Navigation.PushAsync' ve 'MainThread' koduna
			// artık burada ihtiyaç kalmadı.
		}

		// --- Veri Yükleme (DEĞİŞİKLİK YOK) ---
		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadDataAsync();
		}

		private async Task LoadDataAsync()
		{
			_tumKonular = await _veriServisi.GetKonularAsync();
			collectionView.ItemsSource = _tumKonular;
		}
	}
}