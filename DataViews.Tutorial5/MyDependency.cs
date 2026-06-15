//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MindFusion.DataViews.Wpf;


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial5
{
	class MyDependency : IDependency
	{
		public MyDependency()
		{

		}

		#region IDependency Members

		public DependencyType DependencyType
		{
			get;
			set;
		}

		public object From
		{
			get;
			set;
		}

		public object To
		{
			get;
			set;
		}

		#endregion
	}
}
