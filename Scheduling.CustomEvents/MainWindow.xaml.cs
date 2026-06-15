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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Effects;
using System.IO;
using System.Xml;
using Microsoft.Win32;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomEvents
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			_menuSave.Click += new RoutedEventHandler(_menuSave_Click);
			_menuOpen.Click += new RoutedEventHandler(_menuOpen_Click);

			_saveDialog = new SaveFileDialog();
			_openDialog = new OpenFileDialog();

			// To be able to serialize custom events,
			// we have to register their types in the
			// class table of the underlying schedule
			Schedule.RegisterItemClass(typeof(MyEvent), "customEvent", 1);

			// Make the control create events of our type
			// when the user types directly in the control
			_schedule.InteractiveItemType = typeof(MyEvent);

			// Set the displayed date to today
			DateTime today = DateTime.Today;
			_schedule.TimetableSettings.Dates.Clear();
			_schedule.TimetableSettings.Dates.Add(today);

			// Create one event initially and add it to the schedule
			MyEvent myEvent = new MyEvent();
			myEvent.HeaderText = "My Event";
			myEvent.DescriptionText = "This is the event's description.";
			myEvent.CustomField = "This is my event.\nCool, isn't it?";
			myEvent.StartTime = today + new TimeSpan(180 * TimeSpan.TicksPerMinute);
			myEvent.EndTime = today + new TimeSpan(240 * TimeSpan.TicksPerMinute);
			_schedule.Schedule.Items.Add(myEvent);
		}

		void _schedule_ItemClick(object sender, ItemMouseEventArgs e)
		{
			if (e.LeftButton == MouseButtonState.Pressed && e.Clicks > 1)
			{
				_schedule.ResetDrag();

				// Display the custom field of the clicked event
				if (e.Item is MyEvent)
					MessageBox.Show(this, (e.Item as MyEvent).CustomField, "Custom Event");
				else
					MessageBox.Show(this, "This is not a custom event.");
			}
		}

		void _menuOpen_Click(object sender, RoutedEventArgs e)
		{
			if (_openDialog.ShowDialog() == true)
			{
				// Load the schedule from a Xml
				try
				{
					_schedule.Schedule.LoadFrom(_openDialog.FileName);
				}
				catch
				{
					MessageBox.Show("Invalid file format.");
				}
			}
		}

		void _menuSave_Click(object sender, RoutedEventArgs e)
		{

			if (_saveDialog.ShowDialog() == true)
			{
				// Save to Xml for example
				_schedule.Schedule.SaveTo(_saveDialog.FileName);
			}
		}

		private void OnExit(object sender, RoutedEventArgs e)
		{
			this.Close();
		}


		//private Calendar _schedule;
		private SaveFileDialog _saveDialog;
		private OpenFileDialog _openDialog;
	}

	/// <summary>
	/// This is our custom event. It has a single custom field.d
	/// </summary>
	public class MyEvent : MindFusion.Scheduling.Appointment
	{
		/// <summary>
		/// Custom events are required to provide
		/// parameterless constructor.
		/// </summary>
		public MyEvent()
		{
			// Set the custom field to contain the
			// time when the event was created
			_customField = DateTime.Now.ToString("hh:mm tt");
		}

		/// <summary>
		/// A SaveTo override that provides custom serialization
		/// to XML documents for our event.
		/// </summary>
		public override void SaveTo(System.Xml.XmlElement element, XmlSerializationContext context)
		{
			context.WriteString(_customField, "customField", element);
			base.SaveTo(element, context);
		}

		/// <summary>
		/// A LoadFrom override that provides custom deserialization
		/// from XML document for our event.
		/// </summary>
		public override void LoadFrom(System.Xml.XmlElement element, XmlSerializationContext context)
		{
			_customField = context.ReadString("customField", element);
			base.LoadFrom(element, context);
		}

		/// <summary>
		/// A CopyOccurrence override that enables support of recurrence
		/// with our event.
		/// </summary>
		protected override void CopyOccurrence(Item master)
		{
			_customField = (master as MyEvent).CustomField;

			base.CopyOccurrence(master);
		}

		/// <summary>
		/// A Clone override that enables interactive item cloning.
		/// </summary>
		public override object Clone()
		{
			MyEvent clone = new MyEvent();

			// The following code replicates the code used in
			// the Appointment's Clone method
			clone.AllDayEvent = this.AllDayEvent;
			clone.DescriptionText = this.DescriptionText;
			clone.EndTime = this.EndTime;
			clone.HeaderText = this.HeaderText;
			clone.Location = this.Location;
			clone.Locked = this.Locked;
			clone.Priority = this.Priority;
			clone.Reminder = this.Reminder;
			//clone.SelectedStyle = this.SelectedStyle.Clone() as Style;
			clone.StartTime = this.StartTime;
			//clone.Style = this.Style.Clone() as Style;
			clone.Tag = this.Tag;
			clone.Task = this.Task;
			clone.Visible = this.Visible;

			foreach (Resource resource in this.Resources)
				clone.Resources.Add(resource);

			foreach (Contact contact in this.Contacts)
				clone.Contacts.Add(contact);

			// Now copy the custom fields
			clone.CustomField = this.CustomField;

			return clone;
		}


		/// <summary>
		/// Gets or sets the custom field.
		/// </summary>
		public string CustomField
		{
			get { return _customField; }
			set
			{
				_customField = value;

				// Mark this event as an exception if it is a recurrence instance
				if (Recurrence != null)
					Recurrence.MarkException(this, false);
			}
		}


		private string _customField;
	}
}
