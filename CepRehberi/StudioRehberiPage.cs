using CepRehberi.Models;
using CepRehberi.Services;
using CepRehberi.Converters; // Converter'ları kullanmak için
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;

namespace CepRehberi
{
	public class StudioRehberiPage : ContentPage
	{
		private readonly StudioServisi _studioServisi;
		private CollectionView collectionView;

		public StudioRehberiPage(StudioServisi studioServisi)
		{
			_studioServisi = studioServisi;
			Title = "Studio Rehberi";
			BackgroundColor = Color.FromArgb("#f0f0f0");
			Padding = new Thickness(5);

			SetupUI();
			LoadData();
		}

		private void SetupUI()
		{
			collectionView = new CollectionView();

			collectionView.ItemTemplate = new DataTemplate(() =>
			{
				// 1. İKON (Sol Taraf) - Geri Getirdik!
				// Eğer özel bir ikon converter'ın yoksa sabit bir ikon veya baş harf gösterebiliriz.
				// Şimdilik 'KategoriToIconConverter'ı burada da kullanalım veya sabit bir görsel verelim.
				var iconLabel = new Label
				{
					Text = "🛠️", // Varsayılan Studio İkonu
					FontSize = 32,
					VerticalOptions = LayoutOptions.Center,
					HorizontalOptions = LayoutOptions.Center,
					WidthRequest = 50
				};

				// 2. YAZILAR (Sağ Taraf)
				var terimLabel = new Label
				{
					FontSize = 18,
					FontAttributes = FontAttributes.Bold,
					TextColor = Colors.Black
				};
				terimLabel.SetBinding(Label.TextProperty, "Terim");

				var tanimLabel = new Label
				{
					FontSize = 13,
					TextColor = Colors.DarkSlateGray,
					LineBreakMode = LineBreakMode.TailTruncation,
					MaxLines = 2
				};
				tanimLabel.SetBinding(Label.TextProperty, "Tanim");

				var textLayout = new VerticalStackLayout
				{
					Spacing = 2,
					Children = { terimLabel, tanimLabel }
				};

				// 3. YATAY DÜZEN (İkon + Yazı)
				var mainLayout = new Grid
				{
					ColumnDefinitions = new ColumnDefinitionCollection
					{
						new ColumnDefinition(GridLength.Auto), // İkon sığacak kadar
						new ColumnDefinition(GridLength.Star)  // Yazı kalanı kaplayacak
					},
					ColumnSpacing = 10,
					Padding = 15
				};

				mainLayout.Add(iconLabel, 0, 0);
				mainLayout.Add(textLayout, 1, 0);

				// 4. TIKLAMA OLAYI (Garanti Yöntem)
				var tapGesture = new TapGestureRecognizer();
				tapGesture.Tapped += OnKartTiklandi;
				mainLayout.GestureRecognizers.Add(tapGesture);

				return new Frame
				{
					Content = mainLayout,
					Margin = new Thickness(5, 5),
					CornerRadius = 10,
					HasShadow = true,
					BackgroundColor = Colors.White,
					BorderColor = Colors.Transparent,
					Padding = 0 // İçerik padding'i Grid'de
				};
			});

			Content = collectionView;
		}

		private void LoadData()
		{
			// Verileri servisten çek
			var terimler = _studioServisi.GetTerimler();
			collectionView.ItemsSource = terimler;
		}

		// Tıklama Olayı
		private async void OnKartTiklandi(object sender, TappedEventArgs e)
		{
			// Tıklanan çerçevenin içindeki veriyi buluyoruz
			var layout = (Grid)sender;
			var secilenTerim = layout.BindingContext as StudioTerim;

			if (secilenTerim != null)
			{
				// Popup'ı aç
				var popup = new BilgiPopup(secilenTerim);
				await this.ShowPopupAsync(popup);
			}
		}
	}
}