//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.ComponentModel;

namespace MindFusion.DataViews.Wpf.Samples.CS.Model
{
	public class Allocation : INotifyPropertyChanged
	{
		public Allocation()
		{
		}

		private DateTime start;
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

		private DateTime end;
		public DateTime End
		{
			get { return end; }
			set
			{
				if (end == value)
					return;
				end = value;
				RaisePropertyChanged("End");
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


		private Task task;
		public Task Task
		{
			get { return task; }
			set
			{
				if (task == value)
					return;
				task = value;
				RaisePropertyChanged("Task");
			}
		}

		private Asset asset;
		public Asset Asset
		{
			get { return asset; }
			set
			{
				if (asset == value)
					return;
				asset = value;
				RaisePropertyChanged("Asset");
			}
		}

		protected void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (PropertyChanged != null)
				PropertyChanged(this, e);
		}

		private void RaisePropertyChanged(string propertyName)
		{
			OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		public event PropertyChangedEventHandler PropertyChanged;
	}
}
