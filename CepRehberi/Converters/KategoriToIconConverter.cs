using System.Globalization;
using Microsoft.Maui.Controls;
using System;
namespace CepRehberi.Converters
{
	// Bu sınıf, string (Kategori) verisini string (İkon) verisine dönüştürür
	public class KategoriToIconConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			var kategori = value as string;
			if (string.IsNullOrEmpty(kategori)) return "❔";

			// Kategoriye göre bir ikon (emoji) döndür
			switch (kategori)
			{
				case "C# Temel":
					return "📚"; // Kitap
				case "OOP":
					return "🧬"; // DNA (Yapı)
				case "LINQ":
					return "🔍"; // Büyüteç
				case "SQL":
					return "💾"; // Disk
				case "Entity Framework":
					return "🔗"; // Zincir
				case "Async / Await":
					return "⏳"; // Kum saati
				case "Dependency Injection":
					return "💉"; // Şırınga (Enjeksiyon)
				case "VS / .NET":
					return "💻"; // Bilgisayar
				default:
					return "❔"; // Soru işareti
			}
		}

		// Bu projede geri dönüştürmeye (ConvertBack) ihtiyacımız yok
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}