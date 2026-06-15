//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace MindFusion.Scheduling.Wpf.Samples.CS.ResourceTable
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			_calendar.BeginInit();

			Contact contact1 = new Contact();
			Contact contact2 = new Contact();
			Contact contact3 = new Contact();
			Contact contact4 = new Contact();
			Contact contact5 = new Contact();
			Contact contact6 = new Contact();
			Contact contact7 = new Contact();
			Contact contact8 = new Contact();
			Contact contact9 = new Contact();
			Contact contact10 = new Contact();

			contact1.FirstName = "Mike";
			contact1.Id = "IdMike";
			contact1.Name = "Mike";
			contact2.FirstName = "Greg";
			contact2.Id = "IdGreg";
			contact2.Name = "Greg";
			contact3.FirstName = "Tom";
			contact3.Id = "IdTom";
			contact3.Name = "Tom";
			contact4.FirstName = "Mando";
			contact4.Id = "IdMando";
			contact4.Name = "Mando";
			contact5.FirstName = "Alfredo";
			contact5.Id = "IdAlfredo";
			contact5.Name = "Alfredo";
			contact6.FirstName = "Chuck";
			contact6.Id = "IdChuck";
			contact6.Name = "Chuck";
			contact7.FirstName = "JJ";
			contact7.Id = "IdJJ";
			contact7.Name = "JJ";
			contact8.FirstName = "Luis";
			contact8.Id = "IdLuis";
			contact8.Name = "Luis";
			contact9.FirstName = "Scott";
			contact9.Id = "IdScott";
			contact9.Name = "Scott";
			contact10.FirstName = "Ramon";
			contact10.Id = "IdRamon";
			contact10.Name = "Ramon";

			_calendar.ItemContacts.Add(contact1);
			_calendar.ItemContacts.Add(contact2);
			_calendar.ItemContacts.Add(contact3);
			_calendar.ItemContacts.Add(contact4);
			_calendar.ItemContacts.Add(contact5);
			_calendar.ItemContacts.Add(contact6);
			_calendar.ItemContacts.Add(contact7);
			_calendar.ItemContacts.Add(contact8);
			_calendar.ItemContacts.Add(contact9);
			_calendar.ItemContacts.Add(contact10);

			// Create the appointments
			Appointment app;

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "21965 Carbon Mesa Rd (1)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "777 Ocampo Dr (1)";
			app.Priority = -1;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "401 Almar Ave (1)";
			app.Priority = -2;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "16680 Charmel Ln (1)";
			app.Priority = -3;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "10785 Queensland St (1)";
			app.Priority = -4;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "1237 25th St (1)";
			app.Priority = -5;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "3569 Veteran Ave (1)";
			app.Priority = -6;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 28);
			app.EndTime = new DateTime(2006, 3, 29);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMike"]);
			app.HeaderText = "242 Aderno Way (1)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdGreg"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdScott"]);
			app.HeaderText = "8359 Hollywood Blvd (17)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdGreg"]);
			app.HeaderText = "2788 Monte Mar Ter (14)";
			app.Priority = -1;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			// Dummy item to expand the rows of certain resources
			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdGreg"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdTom"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMando"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdAlfredo"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdChuck"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdLuis"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdScott"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdRamon"]);
			app.HeaderText = "";
			app.Priority = -100;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			// Dummy item #2
			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdTom"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdAlfredo"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdChuck"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdLuis"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdRamon"]);
			app.HeaderText = "";
			app.Priority = -100;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 29);
			app.EndTime = new DateTime(2006, 3, 30);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdGreg"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdChuck"]);
			app.HeaderText = "11301 Wilshire Blvd. (43)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdTom"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdScott"]);
			app.HeaderText = "6200 San Fernando Rd (?)";
			app.Priority = -1;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 29);
			app.EndTime = new DateTime(2006, 3, 30);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdTom"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.HeaderText = "247 W San Bernardino Rd (17)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMando"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.HeaderText = "1156 Napoli Dr (6)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMando"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdLuis"]);
			app.HeaderText = "1801 San Vicente Blvd (16)";
			app.Priority = -1;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 29);
			app.EndTime = new DateTime(2006, 3, 30);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMando"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdScott"]);
			app.HeaderText = "245 Maple Dr (7)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 30);
			app.EndTime = new DateTime(2006, 3, 31);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdMando"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.HeaderText = "162 Acari Dr (16)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 27);
			app.EndTime = new DateTime(2006, 3, 28);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdAlfredo"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdChuck"]);
			app.HeaderText = "427 Mesa Lila Rd (21)";
			app.Priority = 0;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			app = new Appointment();
			app.StartTime = new DateTime(2006, 3, 30);
			app.EndTime = new DateTime(2006, 3, 31);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdChuck"]);
			app.Contacts.Add(_calendar.Schedule.Contacts["IdJJ"]);
			app.HeaderText = "2201 Beverly Dr (41)";
			app.Priority = -1;
			app.AllowMove = false;
			app.AllowChangeStart = false;
			app.AllowChangeEnd = false;
			_calendar.Schedule.Items.Add(app);

			_calendar.EndInit();
		}
	}
}
