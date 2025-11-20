namespace CepRehberi.Models
{
	// ObservableObject ve karmaşık attribute'ları kaldırdık.
	// Doğrudan standart C# özellikleri kullanıyoruz.
	public class ProjeOneri
	{
		public string Baslik { get; set; }
		public string Seviye { get; set; }
		public string Tanim { get; set; }
		public string GerekliAraclar { get; set; }
		public string KodOrnegi { get; set; }
		
	}
}