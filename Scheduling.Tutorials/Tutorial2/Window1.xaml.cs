//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial2
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			Appointment app = new Appointment();
			app.HeaderText = "Meet George";
			app.DescriptionText = "This is a sample appointment";
			app.StartTime = new DateTime(2006, 1, 10, 14, 0, 0);
			app.EndTime = new DateTime(2006, 1, 10, 16, 30, 0);

			calendar1.Schedule.Items.Add(app);

			Recurrence rec = new Recurrence();
			rec.Pattern = RecurrencePattern.Weekly;
			rec.DaysOfWeek = DaysOfWeek.Monday | DaysOfWeek.Wednesday;
			rec.Weeks = 2;
			rec.StartDate = new DateTime(2006, 1, 10);
			rec.RecurrenceEnd = RecurrenceEnd.Never;

			app.Recurrence = rec;
		}
	}
}
