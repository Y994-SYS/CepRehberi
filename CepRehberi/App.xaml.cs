namespace CepRehberi
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();

			// Ana sayfa olarak AppShell'i gösteriyoruz.
			// O karmaşık kodlara gerek yok.
			//MainPage = new AppShell();
			// Başlangıçta SessizKodSplashPage'i göster
			MainPage = new SessizKodSplashPage();
		}
	}
}