//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial1
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			calendar.BeginInit();
			calendar.TimetableSettings.Dates.Clear();

			for (int i = 0; i < 5; i++)
			{
				calendar.TimetableSettings.Dates.Add(
					DateTime.Today + new TimeSpan(i, 0, 0, 0));
			}

			calendar.EndInit();
		}
	}
}
