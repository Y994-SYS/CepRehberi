using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CepRehberi.Services;
// ProjelerPage için namespace gerekirse ekle: using CepRehberi;

namespace CepRehberi
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.UseMauiCommunityToolkit() // Community Toolkit'i başlatır
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				});

#if DEBUG
			builder.Logging.AddDebug();
#endif

			// --- 1. SERVİSLERİ KAYDET (Dependency Injection) ---
			// Singleton: Uygulama boyunca tek bir örneği yaşar.
			builder.Services.AddSingleton<VeriYonetimiServisi>();
			builder.Services.AddSingleton<StudioServisi>();
			// VeriServisi ve SozlukServisi static olduğu için buraya eklemeye gerek yok.

			// --- 2. SAYFALARI KAYDET ---
			// Transient: Her istendiğinde yeni bir sayfa oluşturur.

			builder.Services.AddTransient<KonularPage>();
			builder.Services.AddTransient<KelimelerPage>();
			builder.Services.AddTransient<StudioRehberiPage>();

			// ★★★ İŞTE UNUTTUĞUMUZ SATIR BURADA: ★★★
			builder.Services.AddTransient<ProjelerPage>();

			// Ana Sekme Sayfası da servislere erişeceği için onu da kaydediyoruz
			builder.Services.AddTransient<AnaSekmeSayfasi>();

			return builder.Build();
		}
	}
}