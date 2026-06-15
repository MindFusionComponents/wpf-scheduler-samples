//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using MindFusion.HolidayProviders;
using System.Diagnostics;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Holidays
{
	/// <summary>
	/// A CellPresenter for holiday cells.
	/// </summary>
	public class HolidayPresenter : CellPresenter
	{
		private LocalInfo li;
		static HolidayPresenter()
		{
			DefaultStyleKeyProperty.OverrideMetadata(typeof(HolidayPresenter),
				new FrameworkPropertyMetadata(typeof(HolidayPresenter)));
		}

		public HolidayPresenter(Calendar calendar, LocalInfo info)
			: base(calendar)
		{
			li = info;
			li.Changed += LocalInfoChanged;
			Color = Colors.Yellow;
			Image = new BitmapImage(new Uri("/Holidays;component/Resources/005.png", UriKind.Relative));
			Loaded += (s, e) => UpdateState();
		}

		private void LocalInfoChanged(object sender, EventArgs args)
		{
			UpdateState();
		}

		protected override void OnEndTimeChanged(DateTime oldTime, DateTime newTime)
		{
			if (IsLoaded)
				UpdateState();

			base.OnEndTimeChanged(oldTime, newTime);
		}

		private void UpdateState()
		{
			if (EndTime == DateTime.MinValue)
				return;

			Holiday[] USHolidays = null;
			if(li.CurrentLocale.Contains("USA"))
				USHolidays = new USHolidayProvider().GetHolidays(
				 new DateTime(StartTime.Year, StartTime.Month, 1),
				 new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));


			Holiday[] GermanHolidays = null;
			if (li.CurrentLocale.Contains("Germany"))
				GermanHolidays = new GermanyHolidayProvider().GetHolidays(
				 new DateTime(StartTime.Year, StartTime.Month, 1),
				 new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));


			Holiday[] AustraliaHolidays = null;
			if(li.CurrentLocale.Contains("Australia"))
				AustraliaHolidays = new AustraliaHolidayProvider().GetHolidays(
				new DateTime(StartTime.Year, StartTime.Month, 1),
				new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));

			Holiday[] UKHolidays = null;
			if (li.CurrentLocale.Contains("UK"))
				UKHolidays = new UKHolidayProvider().GetHolidays(
				new DateTime(StartTime.Year, StartTime.Month, 1),
				new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));

			Holiday[] FranceHolidays = null;
			if (li.CurrentLocale.Contains("France"))
				FranceHolidays = new FranceHolidayProvider().GetHolidays(
				new DateTime(StartTime.Year, StartTime.Month, 1),
				new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));

			Holiday[] RussiaHolidays = null;
			if (li.CurrentLocale.Contains("Russia"))
				RussiaHolidays = new RussiaHolidayProvider().GetHolidays(
				new DateTime(StartTime.Year, StartTime.Month, 1),
				new DateTime(StartTime.Year, StartTime.Month, DateTime.DaysInMonth(StartTime.Year, StartTime.Month)));


			StringBuilder builder = new StringBuilder();
			List<string> countries = new List<string>();
			List<string> holidayNames = new List<string>();

			PutHolidays(builder, countries, holidayNames, USHolidays, "USA");
			PutHolidays(builder, countries, holidayNames, AustraliaHolidays, "Australia");
			PutHolidays(builder, countries, holidayNames, GermanHolidays, "Germany");
			PutHolidays(builder, countries, holidayNames, UKHolidays, "UK");
			PutHolidays(builder, countries, holidayNames, FranceHolidays, "France");
			PutHolidays(builder, countries, holidayNames, RussiaHolidays, "Russia");

			if (countries.Count > 1)
			{
				Color = Colors.White;
			}
			else
			{
				if (countries.Count == 1)
					Color = li.LocaleToColor[countries[0]];
			}

			if (builder.Length > 0)
			{
				IsHoliday = true;
				HolidayName = builder.ToString();
			}
			else
			{
				IsHoliday = false;
				HolidayName = null;
			}
		}


		private void PutHolidays(StringBuilder builder, List<string> countries,
			List<string> holidayNames, Holiday[] CurrentHolidays, string currentLocale)
		{
			if (CurrentHolidays != null && CurrentHolidays.Length > 0)
			{
				foreach (Holiday holiday in CurrentHolidays)
				{
					if (holiday.Date <= StartTime && StartTime <= holiday.EndDate)
					{
						if(countries.Count == 0 || !countries.Contains(currentLocale))
							countries.Add(currentLocale);


						if (!holidayNames.Contains(holiday.Title))
						{
							if (builder.Length > 0)
								builder.AppendLine();
							holidayNames.Add(holiday.Title);
							builder.Append(string.Format("({0}) ", currentLocale));
							builder.Append(holiday.Title);
						}
					}
				}
			}
		}


		/// <summary>
		/// Gets or sets a value indicating whether the presenter represents a holiday.
		/// </summary>
		public bool IsHoliday
		{
			get { return (bool)GetValue(IsHolidayProperty); }
			set { SetValue(IsHolidayProperty, value); }
		}

		public static readonly DependencyProperty IsHolidayProperty =
			DependencyProperty.Register("IsHoliday", typeof(bool), typeof(HolidayPresenter), new PropertyMetadata(false));

		/// <summary>
		/// Gets or sets the image displayed in the cell's header.
		/// </summary>
		public ImageSource Image
		{
			get { return GetValue(ImageProperty) as ImageSource; }
			set { SetValue(ImageProperty, value); }
		}

		public static readonly DependencyProperty ImageProperty =
			DependencyProperty.Register("Image", typeof(ImageSource), typeof(HolidayPresenter));

		/// <summary>
		/// Gets or sets the name of the holiday.
		/// </summary>
		public string HolidayName
		{
			get { return (string)GetValue(HolidayNameProperty); }
			set { SetValue(HolidayNameProperty, value); }
		}

		public static readonly DependencyProperty HolidayNameProperty =
			DependencyProperty.Register("HolidayName", typeof(string), typeof(HolidayPresenter));

		/// <summary>
		/// Gets or sets an overlay color for the holiday.
		/// </summary>
		public Color Color
		{
			get { return (Color)GetValue(ColorProperty); }
			set { SetValue(ColorProperty, value); }
		}

		public static readonly DependencyProperty ColorProperty =
			DependencyProperty.Register("Color", typeof(Color), typeof(HolidayPresenter));
	}
}
