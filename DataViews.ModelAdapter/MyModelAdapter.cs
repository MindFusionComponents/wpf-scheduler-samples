//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;


namespace MindFusion.DataViews.Wpf.Samples.CS.ModelAdapter
{
	/// <summary>
	/// An adapter class that wraps a MyModel instance to provide property change notifications
	/// to a ViewModel.
	/// </summary>
	public class MyModelAdapter : INotifyPropertyChanged
	{
		private MyModel model;

		public MyModelAdapter()
			: this(new MyModel())
		{ }

		public MyModelAdapter(MyModel model)
		{
			if (model == null)
				throw new ArgumentNullException("model");
			this.model = model;
		}

		public string ID
		{
			get { return model.ID; }
			set
			{
				if (model.ID == value)
					return;
				model.ID = value;
				OnPropertyChanged("ID");
			}
		}

		public DateTime Begin
		{
			get { return model.Begin; }
			set
			{
				if (model.Begin == value)
					return;
				model.Begin = value;
				OnPropertyChanged("Begin");
			}
		}

		public DateTime End
		{
			get { return model.End; }
			set
			{
				if (model.End == value)
					return;
				model.End = value;
				OnPropertyChanged("End");
			}
		}

		public MyModel Model { get { return model; } }

		#region INotifyPropertyChanged Members

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged(string propertyName)
		{
			if (PropertyChanged != null)
				PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}

		#endregion
	}
}
