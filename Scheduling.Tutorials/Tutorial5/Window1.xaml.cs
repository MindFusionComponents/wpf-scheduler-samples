//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;


namespace MindFusion.Scheduling.Wpf.Samples.CS.Tutorial5
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();
		}

		private void calendar_ItemCreated(object sender, ItemEventArgs e)
		{
			e.Item.DescriptionText = string.Format("This is a sample description for {0}.", e.Item.HeaderText);
			e.Item.Reminder = new Reminder();
		}
	}
}
