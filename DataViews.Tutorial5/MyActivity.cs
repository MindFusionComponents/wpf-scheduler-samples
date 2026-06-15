//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial5
{
	class MyActivity
	{
		public MyActivity()
		{
			Children = new List<MyActivity>();
		}

		public string Name { get; set; }
		public DateTime Start { get; set; }
		public DateTime End { get; set; }
		public double Progress { get; set; }
		public List<MyActivity> Children { get; set; }
	}
}
