//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;


namespace MindFusion.Scheduling.Wpf.Samples.CS.ICalendarFormat
{
	/// <summary>
	/// Interaction logic for LicenseWindow.xaml
	/// </summary>
	public partial class LicenseWindow : Window
	{
		public LicenseWindow()
		{
			InitializeComponent();

			// /ICalendarFormat;component/License.txt
			Stream stream = Application.GetResourceStream(new Uri(
				"ICalendarFormat;component/License.txt", UriKind.Relative)).Stream;

			StreamReader reader = new StreamReader(stream);
			content.Text = reader.ReadToEnd();

			stream.Close();
		}
	}
}
