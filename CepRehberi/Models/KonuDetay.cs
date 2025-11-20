using CommunityToolkit.Mvvm.ComponentModel;

namespace CepRehberi.Models
{
	// 'partial class'ın başına 'public' kelimesi eklendi.
	// TÜM ERİŞİM HATALARI BUNUNLA ÇÖZÜLECEK.
	public partial class KonuDetay : ObservableObject
	{
		[ObservableProperty]
		private string baslik = string.Empty;

		[ObservableProperty]
		private string tanim = string.Empty;

		[ObservableProperty]
		private string ornekKod = string.Empty;

		[ObservableProperty]
		private bool favoriMi = false;

		[ObservableProperty]
		private string okunus = string.Empty;
	}
}