//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomItemTemplates
{
	[ItemPresenter(typeof(MyAppointmentPresenter))]
	public class MyAppointment : Appointment
	{
		public MyAppointment()
		{
			this.Resources.CollectionChanged += new NotifyCollectionChangedEventHandler(Resources_CollectionChanged);
		}

		void Resources_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (Resources.Count > 0)
			{
				MyResource resource = Resources[0] as MyResource;
				Image = resource.Image;
				ResourceName = resource.Name;
			}
			else
			{
				Image = null;
				ResourceName = "";
			}
		}


		public ImageSource Image
		{
			get;
			set;
		}

		public string ResourceName
		{
			get;
			set;
		}
	}
}
