//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//
using System.Globalization;
using System.Windows;
using System.Xml;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Localization
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			calendar.Culture = new CultureInfo("de-DE");

			var document = new XmlDocument();
			document.LoadXml(Properties.Resources.Localization_DE);

			var localizationInfo = new LocalizationInfo();
			localizationInfo.LoadFromXml(document);
			calendar.LocalizationInfo = localizationInfo;

			calendar.ItemClick += OnItemClick;
		}

		private void OnItemClick(object sender, ItemMouseEventArgs e)
		{
			if (e.Clicks == 2)
			{
				// Cancel the current drag operation
				calendar.ResetDrag();

				// Display the appointment editing form
				var form = new AppointmentForm(
					calendar.Schedule, calendar.Culture.DateTimeFormat, calendar.LocalizationInfo);
				form.SetAppointment(e.Item as Appointment);
				form.ShowDialog();
			}
		}
	}
}
