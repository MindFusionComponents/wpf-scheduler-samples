//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows.Controls;
using System.Windows.Data;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomItemTemplates
{
	public class ScrollBarVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			return (bool)value ? ScrollBarVisibility.Auto : ScrollBarVisibility.Hidden;
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
