using System.Text.Json;
using CepRehberi.Models;

namespace CepRehberi.Services
{
	// Bu sınıf, tüm verilerin JSON'a yazılmasından ve okunmasından sorumlu olacak
	public class VeriYonetimiServisi
	{
		// 1. Cihaz hafızasında saklanacak dosyaların adları
		private const string KELIMELER_DOSYASI = "kelimeler.json";
		private const string KONULAR_DOSYASI = "konular.json";
		private const string STUDIO_DOSYASI = "studio_terimleri.json";

		// 2. JSON'ı daha okunaklı (formatlı) kaydetmek için ayar
		private readonly JsonSerializerOptions _jsonOptions = new()
		{
			WriteIndented = true
		};

		// 3. Dosya yolunu bulan yardımcı metot
		private string GetDosyaYolu(string dosyaAdi)
		{
			return Path.Combine(FileSystem.AppDataDirectory, dosyaAdi);
		}

		// --- KELİMELER BÖLÜMÜ ---

		public async Task<List<Kelime>> GetKelimelerAsync()
		{
			string dosyaYolu = GetDosyaYolu(KELIMELER_DOSYASI);

			if (!File.Exists(dosyaYolu))
			{
				var seedData = SozlukServisi.GetKelimeler();
				await KaydetKelimelerAsync(seedData);
				return seedData;
			}

			var json = await File.ReadAllTextAsync(dosyaYolu);
			return JsonSerializer.Deserialize<List<Kelime>>(json);
		}

		public async Task KaydetKelimelerAsync(List<Kelime> kelimeler)
		{
			string dosyaYolu = GetDosyaYolu(KELIMELER_DOSYASI);
			var json = JsonSerializer.Serialize(kelimeler, _jsonOptions);
			await File.WriteAllTextAsync(dosyaYolu, json);
		}

		// --- KONULAR BÖLÜMÜ ---

		public async Task<List<KonuDetay>> GetKonularAsync()
		{
			string dosyaYolu = GetDosyaYolu(KONULAR_DOSYASI);
			if (!File.Exists(dosyaYolu))
			{
				var seedData = VeriServisi.GetKonular();
				await KaydetKonularAsync(seedData);
				return seedData;
			}

			var json = await File.ReadAllTextAsync(dosyaYolu);
			return JsonSerializer.Deserialize<List<KonuDetay>>(json);
		}

		public async Task KaydetKonularAsync(List<KonuDetay> konular)
		{
			string dosyaYolu = GetDosyaYolu(KONULAR_DOSYASI);
			var json = JsonSerializer.Serialize(konular, _jsonOptions);
			await File.WriteAllTextAsync(dosyaYolu, json);
		}

		// --- STUDIO TERİMLERİ BÖLÜMÜ ---

		public async Task<List<StudioTerim>> GetStudioTerimleriAsync()
		{
			string dosyaYolu = GetDosyaYolu(STUDIO_DOSYASI);
			if (!File.Exists(dosyaYolu))
			{
				// ★★★ HATA BURADAYDI VE DÜZELTİLDİ ★★★
				// StudioServisi artık static değil, o yüzden 'new' ile oluşturup çağırıyoruz.
				var seedData = new StudioServisi().GetTerimler();

				await KaydetStudioTerimleriAsync(seedData);
				return seedData;
			}

			var json = await File.ReadAllTextAsync(dosyaYolu);
			return JsonSerializer.Deserialize<List<StudioTerim>>(json);
		}

		public async Task KaydetStudioTerimleriAsync(List<StudioTerim> terimler)
		{
			string dosyaYolu = GetDosyaYolu(STUDIO_DOSYASI);
			var json = JsonSerializer.Serialize(terimler, _jsonOptions);
			await File.WriteAllTextAsync(dosyaYolu, json);
		}
	}
}