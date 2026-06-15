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
using MindFusion.DataViews.Wpf;
using System.Collections.ObjectModel;


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial4
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			// Initialize the activities and dependencies collections.
			ObservableCollection<Activity> activities = new ObservableCollection<Activity>();
			ObservableCollection<Dependency> dependencies = new ObservableCollection<Dependency>();

			// Initialize the resources collection.
			ObservableCollection<Resource> resources = new ObservableCollection<Resource>();

			// Initialize the allocations collection.
			ObservableCollection<ResourceAllocation> allocations = new ObservableCollection<ResourceAllocation>();

			// Create some activities and add them to the respective collection.
			Activity a0 = new Activity()
			{
				StartTime = DateTime.Today,
				EndTime = DateTime.Today,
				Progress = 1,
				ActivityName = "Project start"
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

			// Create some dependencies between the activities.
			dependencies.Add(new Dependency() { From = a0, To = a1, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a0, To = a2, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a2, To = a3, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a1, To = a4, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a3, To = a4, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a1, To = a5, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a4, To = a6, DependencyType = DependencyType.FinishToStart });
			dependencies.Add(new Dependency() { From = a5, To = a6, DependencyType = DependencyType.FinishToStart });

			// Create some resources and allocations.
			Resource r1 = new Resource()
			{
				Title = "Location 1",
				Description = "This is location 1",
			};
			resources.Add(r1);

			ResourceAllocation ra1 = new ResourceAllocation()
			{
				Activity = a1,
				Resource = r1,
				StartTime = a1.StartTime,
				EndTime = a1.EndTime,
				Progress = a1.Progress
			};
			allocations.Add(ra1);

			Resource r2 = new Resource()
			{
				Title = "Location 2",
				Description = "This is location 2",
			};
			resources.Add(r2);

			ResourceAllocation ra2 = new ResourceAllocation()
			{
				Activity = a2,
				Resource = r2,
				StartTime = a2.StartTime,
				EndTime = a2.EndTime.AddDays(-0.5),
				Progress = a2.Progress
			};
			allocations.Add(ra2);

			ResourceAllocation ra3 = new ResourceAllocation()
			{
				Activity = a3,
				Resource = r2,
				StartTime = a3.StartTime,
				EndTime = a3.EndTime,
				Progress = a3.Progress
			};
			allocations.Add(ra3);

			Resource r3 = new Resource()
			{
				Title = "Device 1",
				Description = "This is a device used by Task 5",
			};
			resources.Add(r3);

			ResourceAllocation ra4 = new ResourceAllocation()
			{
				Activity = a5,
				Resource = r3,
				StartTime = a5.StartTime,
				EndTime = a5.EndTime,
				Progress = a5.Progress
			};
			allocations.Add(ra4);

			// Create the project.
			IProjectViewModel project = activityView.CreateViewModel(activities, dependencies, resources, allocations, typeof(Activity), typeof(Dependency), typeof(Resource), typeof(ResourceAllocation));

			// Assign the same project to the resource chart.
			resourceView.DataContext = project;
		}
	}
}