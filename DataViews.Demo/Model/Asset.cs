//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MindFusion.DataViews.Wpf.Samples.CS.Model
{
	public class Asset : INotifyPropertyChanged
	{
		public Asset()
		{
			allocations = new ObservableCollection<Allocation>();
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

		private string desctiption;
		public string Description
		{
			get { return desctiption; }
			set
			{
				if (desctiption == value)
					return;
				desctiption = value;
				RaisePropertyChanged("Description");
			}
		}

		private ObservableCollection<Allocation> allocations;
		public ObservableCollection<Allocation> Allocations
		{
			get { return allocations; }
			set
			{
				if (allocations == value)
					return;
				allocations = value;
				RaisePropertyChanged("Allocations");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged(PropertyChangedEventArgs e)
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
