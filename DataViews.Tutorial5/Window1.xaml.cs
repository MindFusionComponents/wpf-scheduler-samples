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


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial5
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		private IProjectViewModel project;
		private List<MyActivity> myActivities;
		private List<MyDependency> myDependencies;
		private List<MyResource> myResources;
		private List<MyAllocation> myAllocations;

		public Window1()
		{
			InitializeComponent();

			myActivities = new List<MyActivity>();
			myDependencies = new List<MyDependency>();
			myResources = new List<MyResource>();
			myAllocations = new List<MyAllocation>();

			MyActivity a0 = new MyActivity()
			{
				Start = DateTime.Today,
				End = DateTime.Today,
				Progress = 1,
				Name = "Project start"
			};
			myActivities.Add(a0);

			MyActivity a1 = new MyActivity()
			{
				Start = a0.End,
				End = a0.End.AddDays(6),
				Progress = 1,
				Name = "Task 1"
			};
			myActivities.Add(a1);

			MyActivity a2 = new MyActivity()
			{
				Start = a0.End,
				End = a0.End.AddDays(3),
				Progress = 1,
				Name = "Task 2",
			};
			a2.Children.Add(new MyActivity() { Name = "SubTask 2.1", Start = a2.Start, End = a2.Start.AddDays(1), Progress = 1 });
			a2.Children.Add(new MyActivity() { Name = "SubTask 2.2", Start = a2.Start.AddDays(1), End = a2.Start.AddDays(3), Progress = 1 });
			myActivities.Add(a2);

			MyActivity a3 = new MyActivity()
			{
				Start = a2.End,
				End = a2.End.AddDays(1),
				Progress = 1,
				Name = "Task 3"
			};
			myActivities.Add(a3);

			MyActivity a4 = new MyActivity()
			{
				Start = a1.End,
				End = a1.End.AddDays(2),
				Progress = 0.7,
				Name = "Task 4"
			};
			myActivities.Add(a4);

			MyActivity a5 = new MyActivity()
			{
				Start = a1.End,
				End = a1.End.AddDays(3),
				Progress = 0.35,
				Name = "Task 5"
			};
			myActivities.Add(a5);

			MyActivity a6 = new MyActivity()
			{
				Start = a5.End,
				End = a5.End,
				Progress = 0,
				Name = "Project end"
			};
			myActivities.Add(a6);

			// Create some dependencies between the activities.
			myDependencies.Add(new MyDependency() { From = a0, To = a1, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a0, To = a2, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a2, To = a3, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a1, To = a4, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a3, To = a4, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a1, To = a5, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a4, To = a6, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a5, To = a6, DependencyType = DependencyType.FinishToStart });
			myDependencies.Add(new MyDependency() { From = a2.Children[0], To = a2.Children[1], DependencyType = DependencyType.FinishToStart });

			// Create some resources and allocations.
			MyResource r1 = new MyResource()
			{
				Title = "Location 1",
				Description = "This is location 1",
			};
			myResources.Add(r1);
			myAllocations.Add(new MyAllocation() { Activity = a1, Resource=r1, Start = a1.Start, End = a1.End, Progress = a1.Progress });

			MyResource r2 = new MyResource()
			{
				Title = "Location 2",
				Description = "This is location 2"
			};
			myResources.Add(r2);
			myAllocations.Add(new MyAllocation() { Activity = a2, Resource = r2, Start = a2.Start, End = a2.End.AddDays(-0.5), Progress = a2.Progress });
			myAllocations.Add(new MyAllocation() { Activity = a3, Resource = r2, Start = a3.Start, End = a3.End, Progress = a3.Progress });

			MyResource r3 = new MyResource()
			{
				Title = "Device 1",
				Description = "This is a device used by Task 5",
			};
			myResources.Add(r3);
			myAllocations.Add(new MyAllocation() { Activity = a5, Resource = r3, Start = a5.Start, End = a5.End, Progress = a5.Progress });

			// Create the project and associate it with the views.
			project = activityView.CreateViewModel(myActivities, myDependencies, myResources, myAllocations, typeof(MyActivity), typeof(MyDependency), typeof(MyResource), typeof(MyAllocation));
			resourceView.DataContext = project;
		}
	}
}
