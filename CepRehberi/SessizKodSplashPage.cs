namespace CepRehberi
{
	public class SessizKodSplashPage : ContentPage
	{
		public SessizKodSplashPage()
		{
			BackgroundColor = Color.FromArgb("#E8F0F2"); // Pastel mavi-gri

			var label = new Label
			{
				Text = "SESSİZ KOD",
				FontFamily = "Arial",
				FontSize = 40,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#4A4A4A"), // Koyu pastel gri
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
				Opacity = 0,   // Başlangıçta görünmez
				Scale = 0.7    // Başlangıçta küçük
			};

			Content = label;

			// Sayfa yüklendiğinde animasyonu başlat
			this.Loaded += async (s, e) =>
			{
				// Animasyonları paralel (aynı anda) başlat
				await Task.WhenAll(
					label.FadeTo(1, 2500, Easing.CubicIn), // Yavaşça görün
					label.ScaleTo(1, 2500, Easing.CubicOut) // Yavaşça büyü
				);

				// Animasyon bitince çok az bekle
				await Task.Delay(500);

				// ★★★ ÖNEMLİ: Ana uygulamaya (Tab'lara) geçiş yap ★★★
				Application.Current.MainPage = new AppShell();
			};
		}
	}
}