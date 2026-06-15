using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Windows.Media;

namespace MindFusion.Scheduling.Wpf.Samples.CS.Holidays
{
	public class LocalInfo
	{
		public LocalInfo()
		{
			currentLocale = new List<string>();	
		}

		public void AddLocale(string value)
		{
			currentLocale.Add(value);
			Changed(this, EventArgs.Empty);
		}
		public void RemoveLocale(string value)
		{
			currentLocale.Remove(value);
			Changed(this, EventArgs.Empty);
		}
		public List<string> CurrentLocale
		{
			get { return currentLocale; }
			set
			{
				currentLocale = value;
			}
		}
		public Dictionary<string, Color> LocaleToColor
		{
			get { return localeToColor; }
		}

		public event EventHandler Changed;

		private Dictionary<string, Color> localeToColor = new Dictionary<string,Color>(){
															  {"USA", Colors.Red},
															  {"Australia", Colors.Aquamarine},
															  {"UK", Colors.Yellow},
															  {"France", Colors.Coral},
															  {"Germany", Colors.Indigo},
															  {"Russia", Colors.DarkGreen}

														  };
		private List<string> currentLocale;

	}
}
