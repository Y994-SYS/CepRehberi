using CepRehberi; // Sayfalarının olduğu namespace

namespace CepRehberi
{
	public class AppShell : Shell
	{
		public AppShell()
		{
			// --- Ana Sekmeleri (TabBar) Oluştur ---
			this.Items.Add(new TabBar
			{
				Items =
				{
			
					

					// 2. Sekme: C# Konuları
					new ShellContent
					{
						Title = "C# Konuları",
						ContentTemplate = new DataTemplate(typeof(KonularPage))
					},
					
					// 3. Sekme: Sözlük
					new ShellContent
					{
						Title = "Sözlük",
						ContentTemplate = new DataTemplate(typeof(KelimelerPage))
					},
					new ShellContent
					{
						Title = "Studio Rehberi",
						ContentTemplate = new DataTemplate(typeof(StudioRehberiPage))
					},
					new ShellContent
					{
						Title = "Projeler" ,
						ContentTemplate = new DataTemplate(typeof(ProjelerPage))
					}
				}
			});
		}
	}
	
}