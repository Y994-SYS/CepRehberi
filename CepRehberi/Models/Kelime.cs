using CommunityToolkit.Mvvm.ComponentModel;

namespace CepRehberi.Models
{
	public partial class Kelime : ObservableObject
	{
		[ObservableProperty]
		private int id;

		[ObservableProperty]
		private string ingilizce = string.Empty;

		[ObservableProperty]
		private string turkce = string.Empty;

		[ObservableProperty]
		private string aciklama = string.Empty;

		[ObservableProperty]
		private string kategori = string.Empty;

		[ObservableProperty]
		private string okunus = string.Empty;

		[ObservableProperty]
		private string ornek = string.Empty;

		[ObservableProperty]
		private bool favoriMi;
	}
}
