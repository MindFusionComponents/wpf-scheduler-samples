//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows.Data;
using System.Windows.Media;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomItemTemplates
{
	public class FlattenBrushConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			Brush brush = value as Brush;
			if (brush == null)
				return new SolidColorBrush(Colors.Transparent);

			if (brush is SolidColorBrush)
				return brush;

			if (brush is LinearGradientBrush)
			{
				LinearGradientBrush gradient = brush as LinearGradientBrush;
				return new SolidColorBrush(gradient.GradientStops[gradient.GradientStops.Count - 1].Color);
			}

			return new SolidColorBrush(Colors.Transparent);
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
