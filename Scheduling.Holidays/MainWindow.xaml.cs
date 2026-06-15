//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using MindFusion.HolidayProviders;
using System.Diagnostics;
using System.Globalization;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Holidays
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			info = new LocalInfo();
		}
		
		int i = 0;
		private LocalInfo info;

		private void calendar_CellPresenterCreating(object sender, CellPresenterCreatingEventArgs e)
		{
			e.CellPresenter = new HolidayPresenter(calendar, info);
			i++;
		}

		private void USHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("USA");
		}

		private void AustraliaHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("Australia");
		}

		private void GermanyHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("Germany");
		}

		private void UKHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("UK");
		}

		private void FranceHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("France");
		}

		private void RussiaHolidaysEnabled_Checked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.AddLocale("Russia");
		}

		private void USHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("USA");
		}

		private void AustraliaHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("Australia");
		}

		private void GermanyHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("Germany");
		}

		private void UKHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("UK");
		}

		private void FranceHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("France");
		}

		private void RussiaHolidaysEnabled_Unchecked(object sender, RoutedEventArgs e)
		{
			if (info != null)
				info.RemoveLocale("Russia");
		}
		
	}
	
}
