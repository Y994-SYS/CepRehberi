using CommunityToolkit.Mvvm.ComponentModel;

namespace CepRehberi.Models
{
	public partial class StudioTerim : ObservableObject
	{
		[ObservableProperty]
		private string terim = string.Empty;

		[ObservableProperty]
		private string turkce = string.Empty;

		[ObservableProperty]
		private string tanim = string.Empty;

		[ObservableProperty]
		private string ornekOzellikler = string.Empty;

		[ObservableProperty]
		private bool favoriMi = false;
	}
}
