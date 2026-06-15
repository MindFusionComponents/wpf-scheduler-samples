//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial4
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			calendar.InteractiveItemType = typeof(MyApp);

			Schedule.RegisterItemClass(typeof(MyApp), "myapp", 1);
		}

		void calendar_ItemClick(object sender, MindFusion.Scheduling.Wpf.ItemMouseEventArgs e)
		{
			if (e.Item is MyApp)
			{
				if (e.Clicks == 2)
				{
					calendar.ResetDrag();
					MessageBox.Show("This is our item!");
				}
			}
		}
	}
}
