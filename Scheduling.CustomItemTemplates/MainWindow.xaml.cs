//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Resources;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomItemTemplates
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			MyResource resource;
			BitmapImage bitmap;

			resource = new MyResource();
			resource.Name = "Mira Grape";
			bitmap = new BitmapImage();
			bitmap.BeginInit();
			bitmap.UriSource = new Uri("/CustomItemTemplates;component/Resources/Vista_icons_01.png", UriKind.Relative);
			bitmap.EndInit();
			resource.Image = bitmap;
			calendar.ItemResources.Add(resource);

			resource = new MyResource();
			resource.Name = "Simone Vanderos";
			bitmap = new BitmapImage();
			bitmap.BeginInit();
			bitmap.UriSource = new Uri("/CustomItemTemplates;component/Resources/Vista_icons_02.png", UriKind.Relative);
			bitmap.EndInit();
			resource.Image = bitmap;
			calendar.ItemResources.Add(resource);

			resource = new MyResource();
			resource.Name = "Cecil Palace";
			bitmap = new BitmapImage();
			bitmap.BeginInit();
			bitmap.UriSource = new Uri("/CustomItemTemplates;component/Resources/Vista_icons_04.png", UriKind.Relative);
			bitmap.EndInit();
			resource.Image = bitmap;
			calendar.ItemResources.Add(resource);

			calendar.GroupType = GroupType.GroupByResources;

			calendar.ItemCreated += (s, e) =>
			{
				e.Item.Reminder = new Reminder();
				e.Item.DescriptionText = "<Click here to enter description.>";
			};

			calendar.InteractiveItemType = typeof(MyAppointment);

			ThemeComboBox.ItemsSource = new ThemeType[]
			{
				ThemeType.Standard,
				ThemeType.Silver,
				ThemeType.Lila,
				ThemeType.Windows2003,
				ThemeType.Vista,
				ThemeType.Light,
				ThemeType.Black,
				ThemeType.Dark,
				ThemeType.ModernDark,
				ThemeType.ModernLight,
				ThemeType.Nord,
				ThemeType.Vibrant
			};
			ThemeComboBox.SelectedItem = calendar.Theme;
			ThemeComboBox.SelectionChanged += (s, e) =>
			{
				calendar.Theme = (ThemeType)ThemeComboBox.SelectedItem;
			};

			ViewComboBox.ItemsSource = new CalendarView[]
			{
			    CalendarView.SingleMonth,
				CalendarView.MonthRange,
				CalendarView.List,
				CalendarView.WeekRange,
				CalendarView.Timetable,
				CalendarView.ResourceView,
			};
			ViewComboBox.SelectedItem = calendar.CurrentView;
			ViewComboBox.SelectionChanged += (s, e) =>
			{
				calendar.CurrentView = (CalendarView)ViewComboBox.SelectedItem;
			};

			// Create several test appointments
			MyAppointment app = new MyAppointment();
			app.Resources.Add(calendar.ItemResources[0]);
			app.StartTime = DateTime.Today.AddHours(6);
			app.EndTime = DateTime.Today.AddHours(8);
			app.HeaderText = "Appointment";
			app.DescriptionText = string.Format("This is a sample appointment for {0}.", app.Resources[0].Name);
			calendar.Schedule.Items.Add(app);

			app = new MyAppointment();
			app.Resources.Add(calendar.ItemResources[1]);
			app.StartTime = DateTime.Today.AddHours(2);
			app.EndTime = DateTime.Today.AddHours(6);
			app.HeaderText = "Appointment";
			app.DescriptionText = string.Format("This is a sample appointment for {0}, recurring every six hours.", app.Resources[0].Name);
			Recurrence r = new Recurrence();
			r.StartDate = app.StartTime;
			r.Pattern = RecurrencePattern.ByTimeInterval;
			r.Interval = TimeSpan.FromHours(36);
			r.RecurrenceEnd = RecurrenceEnd.Never;
			app.Recurrence = r;
			app.Reminder = new Reminder();
			calendar.Schedule.Items.Add(app);
		}
	}
}
