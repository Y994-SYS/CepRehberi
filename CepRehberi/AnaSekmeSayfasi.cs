using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
// ProjelerPage sınıfını görebilmesi için namespace ekliyoruz (Gerekirse)
using CepRehberi;

namespace CepRehberi
{
	public class AnaSekmeSayfasi : Microsoft.Maui.Controls.TabbedPage
	{
		// Yapıcı metot 'IServiceProvider' alıyor
		public AnaSekmeSayfasi(IServiceProvider serviceProvider)
		{
			// 1. Sekme: C# Konuları
			var konularSayfasi = serviceProvider.GetRequiredService<KonularPage>();
			konularSayfasi.Title = "C# Konuları";

			// 2. Sekme: Sözlük
			var kelimelerSayfasi = serviceProvider.GetRequiredService<KelimelerPage>();
			kelimelerSayfasi.Title = "Sözlük";

			// 3. Sekme: Studio Rehberi
			var studioSayfasi = serviceProvider.GetRequiredService<StudioRehberiPage>();
			studioSayfasi.Title = "Studio Rehberi";

			// 4. Sekme: Projeler (YENİ)
			// Sayfayı doğrudan 'new' ile değil, servis sağlayıcıdan istiyoruz.
			// Böylece standart yapıyı bozmuyoruz.
			var projelerSayfasi = serviceProvider.GetRequiredService<ProjelerPage>();
			projelerSayfasi.Title = "Projeler";
			//projelerSayfasi.IconImageSource = "project_icon.png"; // İkon varsa buradan set edebilirsin

			// Sayfaları sekmelere ekle (NavigationPage içine sararak)
			Children.Add(new NavigationPage(konularSayfasi) { Title = "C# Konuları" });
			Children.Add(new NavigationPage(kelimelerSayfasi) { Title = "Sözlük" });
			Children.Add(new NavigationPage(studioSayfasi) { Title = "Studio" });
			Children.Add(new NavigationPage(projelerSayfasi) { Title = "Projeler" });

			// Android için Sekme Çubuğunu Üste Alma Ayarı
			this.On<Microsoft.Maui.Controls.PlatformConfiguration.Android>()
				.SetToolbarPlacement(
					Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.ToolbarPlacement.Top
				);
		}
	}
}