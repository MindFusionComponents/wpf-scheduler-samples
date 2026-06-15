//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;

using MindFusion.Scheduling.Outlook;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial7
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();
		}

		private void _btnImport_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				OutlookImporter importer = new OutlookImporter(calendar.Schedule);
				importer.ImportItems();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void _btnExport_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				OutlookExporter exporter = new OutlookExporter(calendar.Schedule);
				exporter.ExportItems();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}
