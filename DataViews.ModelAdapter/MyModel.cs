//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MindFusion.DataViews.Wpf.Samples.CS.ModelAdapter
{
	/// <summary>
	/// Sample model class that doesn't implement INotifyPropertyChanged.
	/// </summary>
	public class MyModel
	{
		public MyModel()
			: this(DateTime.Today, DateTime.Today.AddDays(1))
		{
		}

		public MyModel(DateTime begin, DateTime end)
		{
			Begin = begin;
			End = end;
			ID = Guid.NewGuid().ToString();
		}

		public string ID
		{
			get;
			set;
		}

		public DateTime Begin
		{
			get;
			set;
		}

		public DateTime End
		{
			get;
			set;
		}
	}
}
