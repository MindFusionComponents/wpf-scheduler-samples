//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace MindFusion.DataViews.Wpf.Samples.CS.Tutorial5
{
	class MyAllocation
	{
		public MyAllocation()
		{
		}

		public MyActivity Activity { get; set; }
		public MyResource Resource { get; set; }
		public DateTime Start { get; set; }
		public DateTime End { get; set; }
		public double Progress { get; set; }
	}
}
