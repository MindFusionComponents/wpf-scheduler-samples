//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.ObjectModel;
using System.Windows;


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial1
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			// As there will be no dependencies in the project, they should be
			// disabled for the view.
			activityView.EnableDependencies = false;
			
			// Initialize the activities collection.
			ObservableCollection<Activity> activities = new ObservableCollection<Activity>();

			// Create some activities and add them to the respective collection.
			Activity a0 = new Activity()
			{
				StartTime = DateTime.Today,     // activity's start
				EndTime = DateTime.Today,       // activity's end
				Progress = 1,                   // activity's progress
				ActivityName = "Project start"  // activity's name
			};
			activities.Add(a0);
			
			Activity a1 = new Activity()
			{
				StartTime = a0.EndTime,
				EndTime = a0.EndTime.AddDays(6),
				Progress = 1,
				ActivityName = "Task 1"
			};
			activities.Add(a1);

			Activity a2 = new Activity()
			{
				StartTime = a0.EndTime,
				EndTime = a0.EndTime.AddDays(3),
				Progress = 1,
				ActivityName = "Task 2"
			};
			activities.Add(a2);

			Activity a3 = new Activity()
			{
				StartTime = a2.EndTime,
				EndTime = a2.EndTime.AddDays(1),
				Progress = 1,
				ActivityName = "Task 3"
			};
			activities.Add(a3);

			Activity a4 = new Activity()
			{
				StartTime = a1.EndTime,
				EndTime = a1.EndTime.AddDays(2),
				Progress = 0.7,
				ActivityName = "Task 4"
			};
			activities.Add(a4);

			Activity a5 = new Activity()
			{
				StartTime = a1.EndTime,
				EndTime = a1.EndTime.AddDays(3),
				Progress = 0.35,
				ActivityName = "Task 5"
			};
			activities.Add(a5);

			Activity a6 = new Activity() 
			{
				StartTime = a5.EndTime,
				EndTime = a5.EndTime,
				Progress = 0,
				ActivityName = "Project end"
			};
			activities.Add(a6);

			// Create the project for the activity view.
			IProjectViewModel project = activityView.CreateViewModel(activities, null, null, null, typeof(Activity), null, null, null);
		}
	}
}
