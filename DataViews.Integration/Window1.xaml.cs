//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using MindFusion.Scheduling;
using MindFusion.Scheduling.Wpf;

namespace MindFusion.DataViews.Wpf.Samples.CS.Integration
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		private static readonly Random rnd = new Random(DateTime.Now.Millisecond);
		private IProjectViewModel project;
		private ObservableCollection<ResourceAllocation> allocations;

		public Window1()
		{
			InitializeComponent();

			DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

			allocations = new ObservableCollection<ResourceAllocation>();

			// Set-up the calendar.
			planner.Culture = Language.GetSpecificCulture();
			planner.TimetableSettings.Orientation = Orientation.Horizontal;
			planner.TimetableSettings.ShowNavigationButtons = true;
			
			planner.Date = start;
			activityView.RelativeTimelineDate = start;

			planner.ItemCreated += planner_ItemCreated;
			planner.ItemModified += planner_ItemModified;

			// Create the IProjectViewModel and use the Calendar.Schedule as Model.
			project = activityView.CreateViewModel(planner.Schedule.Items,
				null, planner.Schedule.Resources, allocations, typeof(Appointment), null, typeof(MindFusion.Scheduling.Resource), typeof(ResourceAllocation));
			resourceView.DataContext = project;
			
			// do not modify end time, when start time is changed (the default is false);
			project.IsEndTimeSticky = true;
		

			// Create some model items and add them the their respective model collections - 
			// in this case Calndar.Schedule.Items and Callendar.ItemResources.
			for (int i = 0; i < 20; i++)
			{
				DateTime time = start.AddDays(rnd.Next(0, 10));
				Appointment a = new Appointment()
				{
					HeaderText = "Item " + (i + 1),
					StartTime = time,
					EndTime = time.AddDays(1),
				};
				planner.Schedule.Items.Add(a);

				if (i % 2 != 0) continue;

				MindFusion.Scheduling.Resource r = new MindFusion.Scheduling.Resource()
				{
					Name = "Resource" + (i/2+1),
				};
				planner.ItemResources.Add(r);
				a.Resources.Add(r);
				
				// Create an allocation between the newly created Appointment and Resource
				// and add it to the resource allocations model collection.
				allocations.Add(Allocate(a, r));
			}
		}

		void planner_ItemModified(object sender, ItemModifiedEventArgs e)
		{
			// Igonre modifications from outside ResourceView.
			if (planner.CurrentView != CalendarView.ResourceView) return;
			bool modified = false;

			// Synchronize allocations.

			foreach (MindFusion.Scheduling.Resource res in e.OldResources)
			{
				if (!e.Item.Resources.Contains(res))
				{
					ResourceAllocation ra = null;
					for (int i = 0; i < allocations.Count; i++)
					{
						if (allocations[i].Resource == res && allocations[i].Activity == e.Item)
						{
							ra = allocations[i];
							break;
						}
					}
					if (ra != null)
					{
						allocations.Remove(ra);
						modified = true;
					}
				}
			}
			foreach (MindFusion.Scheduling.Resource res in e.Item.Resources)
			{
				if (!e.OldResources.Contains(res))
				{
					allocations.Add(Allocate(e.Item, res));
					modified = true;
				}
			}
			if (!modified) return;
		}


		void planner_ItemCreated(object sender, ItemEventArgs e)
		{
			if (planner.CurrentView != CalendarView.ResourceView) return;
			if (e.Item.Resources.Count > 0)
			{
				// Create a resource allocation.
				MindFusion.Scheduling.Resource res = e.Item.Resources[0];
				allocations.Add(Allocate(e.Item, res));
			}
		}

		void ThemeItem_Click(object sender, EventArgs e)
		{
			// dynamically change the theme.
			MenuItem menuItem = (MenuItem)sender;

			ResourceDictionary res = new ResourceDictionary();
			switch (menuItem.Header.ToString())
			{
				case "Generic":
					if (planner.Theme == ThemeType.Standard) return;

					planner.Theme = ThemeType.Standard;
					res.MergedDictionaries.Add(
						new ResourceDictionary() { Source = new Uri(@"/MindFusion.DataViews.Wpf;component/Themes/Generic.xaml", UriKind.RelativeOrAbsolute) });
					break;
				case "Vista":
					if (planner.Theme == ThemeType.Vista) return;

					planner.Theme = ThemeType.Vista;
					res.MergedDictionaries.Add(
						new ResourceDictionary() { Source = new Uri(@"/MindFusion.DataViews.Wpf;component/Themes/Vista.xaml", UriKind.RelativeOrAbsolute) });
					break;
				case "WindowsBlue":
					if (planner.Theme == ThemeType.Windows2003) return;

					planner.Theme = ThemeType.Windows2003;
					res.MergedDictionaries.Add(
						new ResourceDictionary() { Source = new Uri(@"/MindFusion.DataViews.Wpf;component/Themes/WindowsBlue.xaml", UriKind.RelativeOrAbsolute) });
					break;
			}
			if (res.MergedDictionaries.Count > 0)
				Resources = res;
		}

		void CalendarView_Click(object sender, EventArgs e)
		{
			MenuItem menuItem = (MenuItem)sender;
			planner.GroupType = GroupType.None;
			planner.CurrentView = (CalendarView)Enum.Parse(typeof(CalendarView), menuItem.Header.ToString());

			switch (planner.CurrentView)
			{
				case CalendarView.MonthRange:
					if (activityView.TimelineHeader.BottomTimelineSettings.Unit < MindFusion.DataViews.Wpf.TimeUnit.Week)
					{
						activityView.RelativeTimelineDate = planner.Date;
						while (activityView.TimelineHeader.BottomTimelineSettings.Unit != MindFusion.DataViews.Wpf.TimeUnit.Week)
							activityView.DrillOut(activityView.RelativeTimelineDate);
					}
					else
					{
						activityView.RelativeTimelineDate = planner.Date;
						while (activityView.TimelineHeader.BottomTimelineSettings.Unit != MindFusion.DataViews.Wpf.TimeUnit.Week)
							activityView.DrillIn(activityView.RelativeTimelineDate);
					}
					break;
				case CalendarView.SingleMonth:
					break;
				case CalendarView.Timetable:
					if (activityView.TimelineHeader.BottomTimelineSettings.Unit > MindFusion.DataViews.Wpf.TimeUnit.Hour)
					{
						activityView.RelativeTimelineDate = planner.TimetableSettings.Dates[0];
						while (activityView.TimelineHeader.BottomTimelineSettings.Unit != MindFusion.DataViews.Wpf.TimeUnit.Hour)
							activityView.DrillIn(activityView.RelativeTimelineDate);
						while (activityView.TimelineHeader.BottomTimelineSettings.UnitCount > 1)
							activityView.DrillIn(activityView.RelativeTimelineDate);
					}
					else
					{
						activityView.RelativeTimelineDate = planner.TimetableSettings.Dates[0];
						while (activityView.TimelineHeader.BottomTimelineSettings.Unit != MindFusion.DataViews.Wpf.TimeUnit.Hour)
							activityView.DrillOut(activityView.RelativeTimelineDate);
					}
					break;
				case CalendarView.WeekRange:
					break;
				case CalendarView.ResourceView:
					planner.GroupType = GroupType.GroupByResources;
					break;
				default:
					break;
			}
		}

		/// <summary>
		/// Creates a new allocation of a resource to an item.
		/// </summary>
		private ResourceAllocation Allocate(Item item, MindFusion.Scheduling.Resource resource)
		{
			return new ResourceAllocation()
			{
				Activity = item,
				Resource = resource,
				ActivityName = item.HeaderText,
				StartTime = item.StartTime,
				EndTime = item.EndTime
			};
		}

		private void Hide_Checked(object sender, RoutedEventArgs e)
		{
			MenuItem menuItem = sender as MenuItem;
			string header = menuItem.Header.ToString();
			switch (header)
			{
				case "Hide Calendar":
					planner.Visibility = Visibility.Collapsed;
					if (resourceView.Visibility == Visibility.Visible)
						LayoutRoot.ColumnDefinitions[0].Width = new GridLength(0);
					else
						LayoutRoot.RowDefinitions[2].Height = new GridLength(0);
					break;
				case "Hide ResourceChart":
					resourceView.Visibility = Visibility.Collapsed;
					if (planner.Visibility == Visibility.Visible)
						LayoutRoot.ColumnDefinitions[2].Width = new GridLength(0);
					else
						LayoutRoot.RowDefinitions[2].Height = new GridLength(0);
					break;
				case "Hide ActivityChart":
					activityView.Visibility = Visibility.Collapsed;
					LayoutRoot.RowDefinitions[4].Height = new GridLength(0);
					break;
				default:
					break;
			}
		}

		private void Hide_Unchecked(object sender, RoutedEventArgs e)
		{
			MenuItem menuItem = sender as MenuItem;
			string header = menuItem.Header.ToString();
			switch (header)
			{
				case "Hide Calendar":
					planner.Visibility = Visibility.Visible;
					if (resourceView.Visibility == Visibility.Visible)
						LayoutRoot.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
					else
						LayoutRoot.RowDefinitions[2].Height = new GridLength(1, GridUnitType.Star);
					break;
				case "Hide ResourceChart":
					resourceView.Visibility = Visibility.Visible;
					if (planner.Visibility == Visibility.Visible)
						LayoutRoot.ColumnDefinitions[2].Width = new GridLength(1, GridUnitType.Star);
					else
						LayoutRoot.RowDefinitions[2].Height = new GridLength(1, GridUnitType.Star);
					break;
				case "Hide ActivityChart":
					activityView.Visibility = Visibility.Visible;
					LayoutRoot.RowDefinitions[4].Height = new GridLength(1, GridUnitType.Star);
					break;
				default:
					break;
			}
		}

		private void planner_VisibleDateChanged(object sender, MindFusion.Scheduling.Wpf.DateChangedEventArgs e)
		{
			// Synchronize the ActivityChart with the Calendar;
			// The ResourceChart is synchronized with the ActivityChart automatically through binding.
			activityView.RelativeTimelineDate = e.NewDate;
		}
	}
}
