//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

namespace MindFusion.DataViews.Wpf.Samples.CS.Model
{
	public class Link : IDependency
	{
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
