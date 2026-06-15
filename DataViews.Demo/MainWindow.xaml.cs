//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Linq;

using MindFusion.DataViews.Wpf.Samples.CS.Model;

using DateTimePicker = MindFusion.UI.Wpf.DateTimePicker;


namespace MindFusion.DataViews.Wpf.Samples.CS.Demo
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private ObservableCollection<Task> tasks;
		private ObservableCollection<Link> links;
		private ObservableCollection<Asset> assets;
		private ObservableCollection<Allocation> allocations;
		private IProjectViewModel project;
		private static readonly Random rnd = new Random(DateTime.Now.Millisecond);
		private IActivityViewModel stage1, stage2, stage3, stage4;
		private TimelineSettings activeTimelineHeaderSettings;
		private BaseChart currentView;
		private static readonly string missingProject = "There is no project loaded.\nPlease create a new project and try again.";

		public MainWindow()
		{
			InitializeComponent();

			ProjectStart = DateTime.Today;
			ProjectEnd = DateTime.Today.AddMonths(2);

			// Apply some modifications to the ActivityChart.
			SetupCharts();
		}

		/// <summary>
		/// Populate the nonworking time lists in the view.
		/// </summary>
		private void PopulateNonworkingLists()
		{
			nonWorkingDaysList.Items.Clear();
			foreach (var d in project.NonWorkingDays)
				nonWorkingDaysList.Items.Add(d);
			nonWorkingHoursList.Items.Clear();
			foreach (var t in project.NonWorkingHours)
				nonWorkingHoursList.Items.Add(t);
		}

		/// <summary>
		/// Modifies some of the properties on the chart objects
		/// and hook up some event handlers.
		/// </summary>
		private void SetupCharts()
		{
			activityView.RelativeTimelineDate = ProjectStart;
			activityView.TimelineDateTimeUnitsBefore = 0;

			activityView.ActivityClicked += new EventHandler<ProjectMouseEventArgs>(activityView_ActivityClicked);
			activityView.ActivityModified += new EventHandler<ProjectEventArgs>(activityView_ActivityModified);
			activityView.ActivityModifying += new EventHandler<ProjectValidationEventArgs>(activityView_ActivityModifying);
			activityView.DependencyClicked += new EventHandler<ProjectMouseEventArgs>(activityView_DependencyClicked);
			activityView.MouseRightButtonDown += new MouseButtonEventHandler(activityView_MouseRightButtonDown);
			activityView.Loaded += (s, e) =>
			{
				if (activityView.TimelineHeader != null)
				{
					activityView.TimelineHeader.DrillingIn -= TimelineHeader_DrillingIn;
					activityView.TimelineHeader.DrillingOut -= TimelineHeader_DrillingOut;
					activityView.TimelineHeader.DrillingIn += TimelineHeader_DrillingIn;
					activityView.TimelineHeader.DrillingOut += TimelineHeader_DrillingOut;
				}
			};
			activityView.DependencyCreated += new EventHandler<DependencyEventArgs>(activityView_DependencyCreated);

			resourceView.AllocationClicked += new EventHandler<ProjectMouseEventArgs>(resourceView_AllocationClicked);
			resourceView.MouseRightButtonDown += new MouseButtonEventHandler(resourceView_MouseRightButtonDown);
			resourceView.Loaded += (s, e) =>
			{
				if (resourceView.TimelineHeader != null)
				{
					resourceView.TimelineHeader.DrillingIn -= TimelineHeader_DrillingIn;
					resourceView.TimelineHeader.DrillingOut -= TimelineHeader_DrillingOut;
					resourceView.TimelineHeader.DrillingIn += TimelineHeader_DrillingIn;
					resourceView.TimelineHeader.DrillingOut += TimelineHeader_DrillingOut;
				}
			};
		}

		void activityView_DependencyCreated(object sender, DependencyEventArgs e)
		{
			var vm = e.Dependency;
			if (vm.DependencyType == DependencyType.FinishToStart)
			{
				IActivityViewModel source = e.Dependency.From as IActivityViewModel;
				IActivityViewModel target = e.Dependency.To as IActivityViewModel;
				if (WillCreateCycle(target, source))
				{
					MessageBox.Show(
						String.Format("You have created a cyclic dependency between {0} and {1}.\n" +
						"This dependency will be discarded.", source.ActivityName, target.ActivityName),
						"Warning", MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);

					project.RemoveDependency(vm);
					return;
				}

				if (vm.To.StartTime < vm.From.EndTime)
				{
					var result = MessageBox.Show(
						String.Format("You have created a FinishToStart dependency" +
						", but {0} is scheduled to finish before {1} is scheduled to " +
						"start.\n\n\tPress \"Yes\" to adjust {1}'s scheduled start;\n\tPress " +
						"\"No\" to remove the newly created dependency;\n\tPress \"Cance" +
						"l\" to ignore this warning",
						vm.From.ActivityName, vm.To.ActivityName),
						"Warning", MessageBoxButton.YesNoCancel,
						MessageBoxImage.Warning, MessageBoxResult.Yes);
					switch (result)
					{
						case MessageBoxResult.Cancel:
							break;
						case MessageBoxResult.No:
							project.RemoveDependency(vm);
							break;
						case MessageBoxResult.Yes:
							project.StartCompositeOperation();
							AdjustSuccessors(vm.From);
							project.CommitCompositeOperation();
							break;
						default:
							break;
					}
				}
			}
		}

		void TimelineHeader_DrillingOut(object sender, DrillValidationRoutedEventArgs e)
		{
			var th = sender as TimelineHeader;
			if (th.BottomTimelineSettings.Unit >= TimeUnit.Month)
				e.Confirm = false;
		}

		void TimelineHeader_DrillingIn(object sender, DrillValidationRoutedEventArgs e)
		{
			var th = sender as TimelineHeader;
			if (th.BottomTimelineSettings.Unit <= TimeUnit.Hour)
				e.Confirm = false;
		}

		void activityView_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			var menu = TryFindResource("activityContextMenu") as ContextMenu;
			if (menu != null && menu.IsOpen)
				return;
			menu = TryFindResource("dependencyContextMenu") as ContextMenu;
			if (menu != null && menu.IsOpen)
				return;
			menu = TryFindResource("aChartContextMenu") as ContextMenu;
			{
				if (menu != null)
					menu.IsOpen = true;
			}
		}

		private void resourceView_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (project == null)
				return;
			var menu = TryFindResource("allocationContextMenu") as ContextMenu;
			if (menu != null && menu.IsOpen)
				return;
			menu = TryFindResource("resourceContextMenu") as ContextMenu;
			if (menu != null)
			{
				var resources = menu.Items[menu.Items.Count - 1] as MenuItem;
				resources.Visibility = Visibility.Visible;
				foreach (MenuItem m in resources.Items)
				{
					m.Click -= ResourceDelete_Click;
				}
				resources.Items.Clear();
				if (!HasItems(project.Resources))
					resources.Visibility = Visibility.Collapsed;
				foreach (var res in project.Resources)
				{
					MenuItem m = new MenuItem() { Header = res.Title, Tag = res };
					m.Click += ResourceDelete_Click;
					resources.Items.Add(m);
				}

				menu.IsOpen = true;
			}
		}

		private void ResourceCreate_Click(object sender, RoutedEventArgs e)
		{
			// Create a new resource and add it to the project.
			project.CreateResource();
		}

		private void ResourceDelete_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var r = src.Tag as IResourceViewModel;
			if (r == null) return;

			// Remove a resource from the project.
			project.RemoveResource(r);
		}

		private void resourceView_AllocationClicked(object sender, ProjectMouseEventArgs e)
		{
			if (!e.RightButtonDown)
				return;
			var menu = TryFindResource("allocationContextMenu") as ContextMenu;
			if (menu != null)
			{
				foreach (MenuItem m in menu.Items)
					m.Tag = e.Element;
				menu.IsOpen = true;
			}
		}

		private void AllocationDelete_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var v = src.Tag as AllocationPresenter;
			if (v == null) return;
			var vm = v.DataContext as IResourceAllocationViewModel;
			if (vm == null) return;

			// Remove a resource allocation from the project.
			project.RemoveResourceAllocation(vm);
		}

		private void activityView_DependencyClicked(object sender, ProjectMouseEventArgs e)
		{
			if (!e.RightButtonDown)
				return;
			var menu = TryFindResource("dependencyContextMenu") as ContextMenu;
			if (menu != null)
			{
				foreach (MenuItem m in menu.Items)
					m.Tag = e.Element;
				menu.IsOpen = true;
			}
		}

		private void DependencyType_Click(object sender, RoutedEventArgs e)
		{
			// Cycle through available dependency types.
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var v = src.Tag as DependencyPresenter;
			if (v == null) return;
			var vm = v.DataContext as IDependencyViewModel;
			if (vm == null) return;

			if (vm.DependencyType == (DependencyType)3)
				vm.DependencyType = 0;
			else
				vm.DependencyType++;
		}

		private void DependencyDelete_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var v = src.Tag as DependencyPresenter;
			if (v == null) return;
			var vm = v.DataContext as IDependencyViewModel;
			if (vm == null) return;

			// Removes a dependency from the project.
			project.RemoveDependency(vm);
		}

		void activityView_ActivityModifying(object sender, ProjectValidationEventArgs e)
		{
			// prevent interactive modification of the activity's start before the project start.
			var activity = e.Element as IActivityViewModel;
			if (activity.StartTime < ProjectStart || activity.EndTime > ProjectEnd)
				e.Confirm = false;

			// check and prevent if the current modification 
			// will break a dependent corelation of FinishToStart type.

			if (!IsLinked(activity))
				return;

			DateTime min = ProjectStart;
			foreach (var a in GetPredecessors(activity))
				if (min < a.EndTime)
					min = a.EndTime;

			if (activity.StartTime < min)
				e.Confirm = false;

		}

		void activityView_ActivityModified(object sender, ProjectEventArgs e)
		{
			var activity = e.Element as IActivityViewModel;

			if (!IsLinked(activity))
				return;
			// Set-up a composite command to add all subsecquent changes in successors
			// to the project undo history as a single operation.
			project.StartCompositeOperation();
			AdjustSuccessors(activity);
			project.CommitCompositeOperation();
		}

		private void AdjustSuccessors(IActivityViewModel predecessor)
		{
			foreach (var activity in GetSuccessors(predecessor))
			{
				if (activity.StartTime < predecessor.EndTime)
				{
					if (WillCreateCycle(activity, predecessor))
						continue;
					// Create a ChangeItemCommand to add the change to the project undo history.
					var command = new ChangeItemCommand(project, activity);
					activity.StartTime = predecessor.EndTime;
					project.ExecuteCommand(command);
					AdjustSuccessors(activity);
				}
			}
		}

		/// <summary>
		/// Checks if the new dependency will create a cycle.
		/// </summary>
		private bool WillCreateCycle(IActivityViewModel source, IActivityViewModel target)
		{
			foreach (IActivityViewModel successor in GetSuccessors(source))
			{
				if (successor == target)
					return true;
				return WillCreateCycle(successor, target);
			}
			return false;
		}

		private void activityView_ActivityClicked(object sender, ProjectMouseEventArgs e)
		{
			if (!e.RightButtonDown)
				return;
			if (!(e.Element is ActivityPresenter))
				return;

			var menu = TryFindResource("activityContextMenu") as ContextMenu;
			if (menu != null)
			{
				foreach (MenuItem m in menu.Items)
					m.Tag = e.Element;

				var collapse = menu.Items[menu.Items.Count - 3] as MenuItem; // Expand /Collapse
				var a = (e.Element as ActivityPresenter).DataContext as IActivityViewModel;
				if (a != null)
					collapse.Header = a.IsExpanded ? "Collapse" : "Expand";

				var resources = menu.Items[menu.Items.Count - 2] as MenuItem; // Allocate resource menu item.
				foreach (MenuItem m in resources.Items)
					m.Click -= resourceMenu_Click;
				resources.Items.Clear();
				foreach (var resource in project.Resources) // Populate the menu item with data.
				{
					MenuItem m = new MenuItem() { Header = resource.Title, Tag = resource };
					m.Click += new RoutedEventHandler(resourceMenu_Click);
					resources.Items.Add(m);
				}
				resources.Items.Add(new MenuItem() { Header = "Define resource...", Tag = "create new" });
				(resources.Items[resources.Items.Count - 1] as MenuItem).Click += resourceMenu_Click;

				var resources2 = menu.Items[menu.Items.Count - 1] as MenuItem; // Deallocate resource menu item.
				resources2.Visibility = Visibility.Visible;
				foreach (MenuItem m in resources2.Items)
					m.Click -= resourceMenu2_Click;
				resources2.Items.Clear();
				foreach (var r in (((e.Element as ActivityPresenter).DataContext as IActivityViewModel).ResourceAllocations))
				{
					MenuItem m = new MenuItem() { Header = r.Resource.Title, Tag = r };
					m.Click += new RoutedEventHandler(resourceMenu2_Click);
					resources2.Items.Add(m);
				}
				if (resources2.Items.Count == 0)
					resources2.Visibility = Visibility.Collapsed;

				menu.IsOpen = true;
			}
		}

		private void resourceMenu2_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;

			if (src.Tag == null) return;
			var r = src.Tag as IResourceAllocationViewModel;
			if (r == null) return;

			// Remove a resource allocation from the project.
			project.RemoveResourceAllocation(r);
		}

		private void resourceMenu_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			IResourceViewModel r;
			if (src.Tag.ToString() == "create new")
			{
				//tabControl.SelectedIndex = 1;
				r = project.CreateResource();
				int cnt = 0;
				foreach (var res in project.Resources)
				{
					if (res.Title == null)
						continue;
					if (res.Title.Contains("New resource"))
						cnt++;
				}
				r.Title = String.Format("New resource {0}", cnt + 1); ;
			}
			else
				r = src.Tag as IResourceViewModel;
			var a = ((src.Parent as MenuItem).Tag as ActivityPresenter).DataContext as IActivityViewModel;
			if (r == null || a == null) return;

			// Allocate a resource "r" to an activity "a"
			project.CreateResourceAllocation(r, a);
		}

		private void CreateSubactivity_Click(object sender, RoutedEventArgs e)
		{
			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var v = src.Tag as ActivityPresenter;
			if (v == null) return;
			var vm = v.DataContext as IActivityViewModel;
			if (vm == null) return;

			DateTime start = vm.StartTime;

			// Create a subactivity for an activity.
			var newVM = project.CreateActivity(vm, -1);
			newVM.ActivityName = "Child of " + "\"" + vm.ActivityName + "\"";
			newVM.StartTime = start;
			newVM.Duration = TimeSpan.FromDays(1);
		}

		private void DeleteActivity_Click(object sender, RoutedEventArgs e)
		{

			var src = sender as MenuItem;
			if (src.Tag == null) return;
			var v = src.Tag as ActivityPresenter;
			if (v == null) return;
			var vm = v.DataContext as IActivityViewModel;
			if (vm == null) return;

			// Remove an activity from the project.
			project.RemoveActivity(vm);
		}

		/// <summary>
		/// Creates some tasks and links between them.
		/// </summary>
		private void CreateData()
		{
			// Enclose similar actions in a CompositeCommand object
			// to add several different commands as one atomic operation in the project's undo history.

			project.StartCompositeOperation();
			#region Activities

			#region Stage I tasks

			stage1 = project.CreateActivity(null, -1);
			stage1.ActivityName = "Stage I";
			stage1.ScheduleMode = ScheduleMode.Auto;
			stage1.IsExpanded = false;

			var projectStart = project.CreateActivity(stage1, 0);
			projectStart.ActivityName = "Project start";
			projectStart.StartTime = ProjectStart;
			projectStart.EndTime = ProjectStart;
			projectStart.Progress = 1;
			var productDesign = project.CreateActivity(stage1, 1);
			productDesign.ActivityName = "Product design";
			productDesign.StartTime = ProjectStart;
			productDesign.EndTime = ProjectStart.AddDays(5);
			productDesign.Progress = 1;
			var marketResearch = project.CreateActivity(stage1, 2);
			marketResearch.ActivityName = "Market research";
			marketResearch.StartTime = ProjectStart;
			marketResearch.EndTime = ProjectStart.AddDays(1);
			marketResearch.Progress = 1;

			#endregion // Stage I tasks

			#region Stage II tasks

			stage2 = project.CreateActivity(null, -1);
			stage2.ActivityName = "Stage II";
			stage2.ScheduleMode = ScheduleMode.Auto;

			var productionAnalysis = project.CreateActivity(stage2, 0);
			productionAnalysis.ActivityName = "Production analysis";
			productionAnalysis.StartTime = productDesign.EndTime;
			productionAnalysis.EndTime = productDesign.EndTime.AddDays(2);
			productionAnalysis.Progress = 1;
			var productModel = project.CreateActivity(stage2, 1);
			productModel.ActivityName = "Product model";
			productModel.StartTime = productDesign.EndTime;
			productModel.EndTime = productDesign.EndTime.AddDays(3);
			productModel.Progress = 0.66;
			var salesBrochure = project.CreateActivity(stage2, 2);
			salesBrochure.ActivityName = "Sales brochure";
			salesBrochure.StartTime = productDesign.EndTime;
			salesBrochure.EndTime = productDesign.EndTime.AddDays(2);
			salesBrochure.Progress = 0.8;

			#endregion // Stage II tasks

			#region Stage III tasks

			stage3 = project.CreateActivity(null, -1);
			stage3.ActivityName = "Stage III";
			stage3.ScheduleMode = ScheduleMode.Auto;

			var costAnalysis = project.CreateActivity(stage3, 0);
			costAnalysis.ActivityName = "Cost analysis";
			costAnalysis.StartTime = productionAnalysis.EndTime;
			costAnalysis.EndTime = productionAnalysis.EndTime.AddDays(3);
			costAnalysis.Progress = 0.4;
			var productTesting = project.CreateActivity(stage3, 1);
			productTesting.ActivityName = "Product testing";
			productTesting.StartTime = productModel.EndTime;
			productTesting.EndTime = productModel.EndTime.AddDays(4);
			var salesTraining = project.CreateActivity(stage3, 2);
			salesTraining.ActivityName = "Sales training";
			salesTraining.StartTime = salesBrochure.EndTime;
			salesTraining.EndTime = salesBrochure.EndTime.AddDays(2);
			var pricing = project.CreateActivity(stage3, 3);
			pricing.ActivityName = "Pricing";
			pricing.StartTime = salesTraining.EndTime;
			pricing.EndTime = salesTraining.EndTime.AddDays(1);

			#endregion // Stage III tasks

			#region Stage IV tasks

			stage4 = project.CreateActivity(null, -1);
			stage4.ActivityName = "Stage IV";
			stage4.ScheduleMode = ScheduleMode.Auto;

			var projectReport = project.CreateActivity(stage4, 0);
			projectReport.ActivityName = "Project report";
			projectReport.StartTime = productTesting.EndTime;
			projectReport.EndTime = productTesting.EndTime.AddDays(1);
			var projectEnd = project.CreateActivity(stage4, 1);
			projectEnd.ActivityName = "Project end";
			projectEnd.StartTime = projectReport.EndTime;
			projectEnd.EndTime = projectReport.EndTime;

			#endregion // Stage IV tasks

			#endregion // Activities
			project.CommitCompositeOperation();

			project.StartCompositeOperation();
			#region Dependencies

			project.CreateDependency(projectStart, productDesign);
			project.CreateDependency(projectStart, marketResearch);
			project.CreateDependency(productDesign, productionAnalysis);
			project.CreateDependency(productDesign, productModel);
			project.CreateDependency(productDesign, salesBrochure);
			project.CreateDependency(productionAnalysis, costAnalysis);
			project.CreateDependency(productModel, productTesting);
			project.CreateDependency(marketResearch, salesTraining);
			project.CreateDependency(salesBrochure, salesTraining);
			project.CreateDependency(salesTraining, pricing);
			project.CreateDependency(costAnalysis, projectReport);
			project.CreateDependency(productTesting, projectReport);
			project.CreateDependency(pricing, projectReport);
			project.CreateDependency(projectReport, projectEnd);

			#endregion // Dependencies
			project.CommitCompositeOperation();

			project.StartCompositeOperation();
			#region Resources

			var moneyAsset = project.CreateResource();
			moneyAsset.Title = "Financial assets";
			moneyAsset.Description = "Financial assets for outsourcing activities allocated to the project";

			var productsTeam = project.CreateResource();
			productsTeam.Title = "Products team";
			productsTeam.Description = "New Products Dept. assets allocated to the project";

			var analysisTeam = project.CreateResource();
			analysisTeam.Title = "Analysis team";
			analysisTeam.Description = "Analysis Dept. assets allocated to the project";

			#endregion // Resources
			project.CommitCompositeOperation();

			project.StartCompositeOperation();
			#region Allocations

			project.CreateResourceAllocation(moneyAsset, marketResearch);
			project.CreateResourceAllocation(moneyAsset, salesBrochure);
			project.CreateResourceAllocation(moneyAsset, salesTraining);
			project.CreateResourceAllocation(productsTeam, productDesign);
			project.CreateResourceAllocation(productsTeam, productModel);
			project.CreateResourceAllocation(productsTeam, productTesting);
			project.CreateResourceAllocation(analysisTeam, productionAnalysis);
			project.CreateResourceAllocation(analysisTeam, costAnalysis);
			project.CreateResourceAllocation(analysisTeam, pricing);
			project.CreateResourceAllocation(analysisTeam, projectReport);

			#endregion // Allocations
			project.CommitCompositeOperation();
		}

		/// <summary>
		/// Bind the Undo and Redo commands to the respective buttons in the view.
		/// </summary>
		private void SetUpCommandsForUndoRedoButtons(object source)
		{
			btnUndo.SetBinding(Button.CommandProperty,
				new Binding("UndoCommand") { Source = source });
			btnRedo.SetBinding(Button.CommandProperty,
				new Binding("RedoCommand") { Source = source });
		}

		/// <summary>
		/// Handle the nonworking button Click event to assign new nonworking time
		/// periods for the project.
		/// </summary>
		private void nonworking_Click(object sender, RoutedEventArgs e)
		{
			if (project == null)
				return;
			var days = new SortedObservableCollection<DayOfWeek>(true);
			var hours = new TimeRangeCollection(true);

			for (int i = 0; i < rnd.Next(1, 6); i++)
			{
				var d = (DayOfWeek)rnd.Next(0, 6);
				if (!days.Contains(d))
					days.Add(d);
			}

			project.NonWorkingDays = days;

			for (int i = 0; i < rnd.Next(1, 20); i++)
			{
				var t = new TimeRange(rnd.Next(0, 24), rnd.Next(0, 60), rnd.Next(0, 24), rnd.Next(0, 60));
				if (!hours.Contains(t))
					hours.Add(t);
			}

			project.NonWorkingHours = hours;

			PopulateNonworkingLists();
		}

		/// <summary>
		/// Handle the allWorking button Click event to clear nonworking time collection values.
		/// </summary>
		private void allWorking_Click(object sender, RoutedEventArgs e)
		{
			if (project == null) return;
			project.NonWorkingDays = new SortedObservableCollection<DayOfWeek>(true);
			project.NonWorkingHours = new TimeRangeCollection(true);

			PopulateNonworkingLists();
		}

		/// <summary>
		/// Handle the RadioButton.Checked event to set charts' TimelineHeader.Timelines property.
		/// </summary>
		private void timelinesCount_Checked(object sender, RoutedEventArgs e)
		{
			var src = sender as RadioButton;
			if (src.IsChecked.Value && currentView != null && currentView.TimelineHeader != null)
				currentView.TimelineHeader.Timelines = int.Parse(src.Content.ToString());
		}

		/// <summary>
		/// Handle the ComboBox.SelectionChanged event to update the active 
		/// TimelineHeader.TimelineSettings property.
		/// </summary>
		private void timelinesettings_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			var src = sender as ComboBox;
			var settings = (src.SelectedItem as ComboBoxItem).Content.ToString();
			if (currentView == null)
				currentView = activityView;

			switch (settings)
			{
				case "BottomTimelineSettings":
					activeTimelineHeaderSettings = currentView.TimelineHeader.BottomTimelineSettings;
					break;
				case "MiddleTimelineSettings":
					activeTimelineHeaderSettings = currentView.TimelineHeader.MiddleTimelineSettings;
					break;
				case "TopTimelineSettings":
					activeTimelineHeaderSettings = currentView.TimelineHeader.TopTimelineSettings;
					break;
				default:
					activeTimelineHeaderSettings = null;
					break;
			}
			if (activeTimelineHeaderSettings != null)
			{
				timeunit.SelectedIndex = (int)activeTimelineHeaderSettings.Unit;
				unitcount.Text = activeTimelineHeaderSettings.UnitCount.ToString();
				format.Text = activeTimelineHeaderSettings.Format;
			}
		}

		private void unitcount_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
		{
			// Set-up the text box to accept only digit characters.
			var tb = sender as TextBox;
			if (!char.IsDigit(e.Text, 0))
			{
				tb.Text = "1";
				e.Handled = true;
			}
		}

		private void updateSettings_Click(object sender, RoutedEventArgs e)
		{
			if (activeTimelineHeaderSettings == null)
			{
				MessageBox.Show("Please select timeline settings to update first.");
				return;
			}
			activeTimelineHeaderSettings.Unit = (TimeUnit)Enum.Parse(typeof(TimeUnit), (timeunit.SelectedItem as ComboBoxItem).Content.ToString());
			activeTimelineHeaderSettings.UnitCount = int.Parse(unitcount.Text);
			activeTimelineHeaderSettings.Format = format.Text;
		}

		private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			var src = sender as TabControl;
			if (src == null)
				return;
			if (src.SelectedIndex == -1)
				return;
			switch (src.SelectedIndex)
			{
				case -1:
				case 0:
					currentView = activityView;
					datePicker.ClearValue(DateTimePicker.DisplayDateProperty);
					datePicker.SetBinding(DateTimePicker.DisplayDateProperty, new Binding("RelativeTimelineDate") { Source = activityView, Mode = BindingMode.TwoWay });
					btnExpand.IsEnabled = true;
					break;
				case 1:
					currentView = resourceView;
					datePicker.ClearValue(DateTimePicker.DisplayDateProperty);
					datePicker.SetBinding(DateTimePicker.DisplayDateProperty, new Binding("RelativeTimelineDate") { Source = resourceView, Mode = BindingMode.TwoWay });
					btnExpand.IsEnabled = false;
					break;
				default:
					currentView = null;
					break;
			}
		}

		private void newProject_Click(object sender, RoutedEventArgs e)
		{
			CreateProject();
		}

		/// <summary>
		/// Creates a new IProjectViewModel and assigns it to both views.
		/// </summary>
		private void CreateProject()
		{
			activityPanel.IsEnabled = true;

			activityView.DataContext = null;
			resourceView.DataContext = null;
			project = null;
			// Initialize the collections that will hold our model objects.
			tasks = new ObservableCollection<Task>();
			links = new ObservableCollection<Link>();
			assets = new ObservableCollection<Asset>();
			allocations = new ObservableCollection<Allocation>();

			// Create a project for the ActivityChart.
			project = activityView.CreateViewModel(tasks, links, assets, allocations, typeof(Task),
				typeof(Link), typeof(Asset), typeof(Allocation));
			// Assign the project also to the ResourceChart.
			resourceView.DataContext = project;

			// Set up undo support for the project and bind buttons from the view to
			// Undo and Redo commands.
			project.UndoEnabled = true;
			SetUpCommandsForUndoRedoButtons(project);

			// Populate the nonworking time lists in the view.
			PopulateNonworkingLists();
		}

		private void premadeProject_Click(object sender, RoutedEventArgs e)
		{
			CreateProject();
			CreateData();
		}

		/// <summary>
		/// Handle the Button.Click event to expand/collapse nodes in the TreeGrid.
		/// </summary>
		private void btnExpand_Click(object sender, RoutedEventArgs e)
		{
			if (project == null)
				return;

			var btn = sender as Button;
			if (btn.Content.ToString() == "Expand all")
			{
				foreach (var activity in project.Activities)
					activity.IsExpanded = true;
				btn.Content = "Collapse all";
			}
			else if (btn.Content.ToString() == "Collapse all")
			{
				foreach (var activity in project.Activities)
					activity.IsExpanded = false;
				btn.Content = "Expand all";
			}
			else
				return;
		}

		private void CreateActivity_Click(object sender, RoutedEventArgs e)
		{
			if (project == null)
			{ MessageBox.Show(missingProject); return; }
			var a = project.CreateActivity(null, -1);
			a.StartTime = ProjectStart.AddDays(rnd.Next(0, 5));
			a.EndTime = a.EndTime.AddDays(rnd.Next(1, 5));
			a.Progress = rnd.NextDouble();
			a.ActivityName = "New activity...";
		}

		/// <summary>
		/// Calculates the total progress of the current project.
		/// </summary>
		private void CalculateTotalProgress()
		{
			if (project == null)
			{
				totalProgress.Text = String.Format("{0} %", 0);
				return;
			}
			double total = 0;
			int cnt = 0;

			foreach (IActivityViewModel a in project.AllActivities())
			{
				if (a.ScheduleMode == ScheduleMode.Auto)
				{
					total += a.Progress;
					cnt++;
					continue;
				}
				if (HasAutoParent(a))
					continue;

				total += a.Progress;
				cnt++;
			}

			if (cnt == 0)
				totalProgress.Text = String.Format("{0} %", 0);
			else
				totalProgress.Text = String.Format("{0:0.00} %", (double)(total * 100 / cnt));

		}

		/// <summary>
		/// Checks whether a specified activity has a parent with ScheduleMode set to Auto.
		/// </summary>
		private bool HasAutoParent(IActivityViewModel activity)
		{
			if (activity.Parent != null)
			{
				if (activity.Parent.ScheduleMode == ScheduleMode.Auto)
					return true;
				return HasAutoParent(activity.Parent);
			}
			return false;
		}

		private void CalculateProgress_Click(object sender, RoutedEventArgs e)
		{
			CalculateTotalProgress();
		}

		/// <summary>
		/// Gets a list with the direct predecessor activities of the specified activity.
		/// Only FinishToStart connections are considered.
		/// </summary>
		private List<IActivityViewModel> GetPredecessors(IActivityViewModel activity)
		{
			var predecessors = new List<IActivityViewModel>();

			if (project == null)
				return predecessors;

			foreach (var dep in project.Dependencies)
			{
				if (dep.DependencyType != DependencyType.FinishToStart)
					continue;
				var to = dep.To as IActivityViewModel;
				if (to == null)
					continue;
				if (to == activity && dep.From is IActivityViewModel)
					predecessors.Add(dep.From as IActivityViewModel);
			}
			return predecessors;
		}

		/// <summary>
		/// Gets a list with the direct successor activities of the specified activity.
		/// Only FinishToStart connections are considered.
		/// </summary>
		private List<IActivityViewModel> GetSuccessors(IActivityViewModel activity)
		{
			var successors = new List<IActivityViewModel>();
			if (project == null)
				return successors;

			foreach (var dep in project.Dependencies)
			{
				if (dep.DependencyType != DependencyType.FinishToStart)
					continue;
				var from = dep.From as IActivityViewModel;
				if (from == null)
					continue;
				if (from == activity && dep.To is IActivityViewModel)
					successors.Add(dep.To as IActivityViewModel);
			}

			return successors;
		}

		/// <summary>
		/// Gets a value indicating whether the specified activity is linked to another
		/// activity via a dependency connection.
		/// </summary>
		private bool IsLinked(IActivityViewModel activity)
		{
			if (project == null)
				return false;

			foreach (var dep in project.Dependencies)
			{
				if (dep.From as IActivityViewModel == activity
					|| dep.To as IActivityViewModel == activity)
					return true;
			}

			return false;
		}

		private void ExpandCollapse_Click(object sender, RoutedEventArgs e)
		{
			if (project == null) return;
			var m = sender as MenuItem;
			if (m == null || !(m.Tag is ActivityPresenter)) return;

			((m.Tag as ActivityPresenter).DataContext as IActivityViewModel).IsExpanded =
				!((m.Tag as ActivityPresenter).DataContext as IActivityViewModel).IsExpanded;
		}

		private bool HasItems(IEnumerable collection)
		{
			return collection.GetEnumerator().MoveNext();
		}



		/// <summary>
		/// Gets or sets a start date for the current project.
		/// </summary>
		public DateTime ProjectStart
		{
			get { return (DateTime)GetValue(ProjectStartProperty); }
			set { SetValue(ProjectStartProperty, value); }
		}

		public static readonly DependencyProperty ProjectStartProperty =
			DependencyProperty.Register("ProjectStart", typeof(DateTime), typeof(MainWindow), new PropertyMetadata(DateTime.MinValue));


		/// <summary>
		/// Gets or sets an end date for the current project.
		/// </summary>
		public DateTime ProjectEnd
		{
			get { return (DateTime)GetValue(ProjectEndProperty); }
			set { SetValue(ProjectEndProperty, value); }
		}

		public static readonly DependencyProperty ProjectEndProperty =
			DependencyProperty.Register("ProjectEnd", typeof(DateTime), typeof(MainWindow), new PropertyMetadata(DateTime.MaxValue));



	}
}
