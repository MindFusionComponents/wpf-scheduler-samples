//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial5
{
	class FormattingConverter : System.Windows.Data.IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			string format = parameter as string;
			if (format == null)
				return value.ToString();

			return string.Format(culture, format, value);
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
