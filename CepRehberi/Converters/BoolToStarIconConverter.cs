using System.Globalization;
using Microsoft.Maui.Controls;
using System;
namespace CepRehberi.Converters
{
	// bool (true/false) tipini string (ikon) tipine dönüştürür
	public class BoolToStarIconConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			// Gelen 'value' (değer) bool tipinde mi diye kontrol et
			if (value is bool favoriMi)
			{
				// Eğer true ise dolu yıldız, false ise boş yıldız döndür
				return favoriMi ? "⭐️" : "☆";
			}

			// Beklenmedik bir tip gelirse boş yıldız döndür
			return "☆";
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}