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


namespace MindFusion.DataViews.Wpf.Samples.CS.ModelAdapter
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		private IProjectViewModel project;
		private ModelCollection originalModel;
		private ModelCollectionAdapter adaptedModel;

		private static readonly Random rnd = new Random(DateTime.Now.Millisecond);

		public Window1()
		{
			InitializeComponent();

			originalModel = new ModelCollection();
			adaptedModel = new ModelCollectionAdapter(originalModel);

			project = activityView.CreateViewModel(adaptedModel, null, null, null, typeof(MyModelAdapter), null, null, null);
			project.UndoEnabled = true;
		}

		private void CreateFromModel_Click(object sender, RoutedEventArgs e)
		{
			adaptedModel.Add(new MyModelAdapter(new MyModel(DateTime.Now.AddDays(rnd.Next(0, 4)), DateTime.Now.AddDays(rnd.Next(5, 10)))));
		}

		private void RemoveFromModel_Click(object sender, RoutedEventArgs e)
		{
			if (adaptedModel.Count > 0)
				adaptedModel.RemoveAt(adaptedModel.Count - 1);
			else
				MessageBox.Show("No activity to remove.");
		}

		private void ResetModel_Click(object sender, RoutedEventArgs e)
		{
			adaptedModel.Clear();
		}

		private void CreateFromViewModel_Click(object sender, RoutedEventArgs e)
		{
			project.CreateActivity(null, -1);
		}

		private void RemoveFromViewModel_Click(object sender, RoutedEventArgs e)
		{
			if (project.Activities.Count() > 0)
				project.RemoveActivity(project.Activities.ElementAt(project.Activities.Count() - 1));
			else
				MessageBox.Show("No activity to remove.");
		}

		private void ResetViewModel_Click(object sender, RoutedEventArgs e)
		{
			project.ClearActivities();
		}
	}
}
