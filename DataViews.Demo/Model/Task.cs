//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MindFusion.DataViews.Wpf.Samples.CS.Model
{
	public class Task : INotifyPropertyChanged
	{

		public Task()
		{
			subTasks = new ObservableCollection<Task>();
		}

		private string title;
		public string Title
		{
			get { return title; }
			set
			{
				if (title == value)
					return;
				title = value;
				RaisePropertyChanged("Title");
			}
		}

		private DateTime start = DateTime.MinValue;
		public DateTime Start
		{
			get { return start; }
			set
			{
				if (start == value)
					return;

				start = value;
				RaisePropertyChanged("Start");
			}
		}

		private DateTime finish = DateTime.MaxValue;
		public DateTime Finish
		{
			get { return finish; }
			set
			{
				if (finish == value)
					return;

				finish = value;
				RaisePropertyChanged("Finish");
			}
		}

		private double progress;
		public double Progress
		{
			get { return progress; }
			set
			{
				if (progress == value)
					return;

				progress = value;
				RaisePropertyChanged("Progress");
			}
		}

		private ObservableCollection<Task> subTasks;
		public ObservableCollection<Task> SubTasks
		{
			get { return subTasks; }
			set
			{
				if (subTasks == value)
					return;
				subTasks = value;
				RaisePropertyChanged("SubTasks");
			}
		}


		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (PropertyChanged != null)
				PropertyChanged(this, e);
		}

		private void RaisePropertyChanged(string name)
		{
			OnPropertyChanged(new PropertyChangedEventArgs(name));
		}
	}
}
