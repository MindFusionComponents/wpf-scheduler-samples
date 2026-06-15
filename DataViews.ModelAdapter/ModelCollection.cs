//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace MindFusion.DataViews.Wpf.Samples.CS.ModelAdapter
{
	/// <summary>
	/// A simple collection of MyModel items that doesn't implement IList.
	/// </summary>
	public class ModelCollection : IList<MyModel>
	{
		private List<MyModel> items;

		public ModelCollection()
		{
			items = new List<MyModel>();
		}

		#region IList<MyModel> Members

		public int IndexOf(MyModel item)
		{
			return items.IndexOf(item);
		}

		public void Insert(int index, MyModel item)
		{
			items.Insert(index, item);
		}

		public void RemoveAt(int index)
		{
			items.RemoveAt(index);
		}

		public MyModel this[int index]
		{
			get
			{
				return items[index];
			}
			set
			{
				items[index] = value;
			}
		}

		#endregion

		#region ICollection<MyModel> Members

		public void Add(MyModel item)
		{
			items.Add(item);
		}

		public void Clear()
		{
			items.Clear();
		}

		public bool Contains(MyModel item)
		{
			return items.Contains(item);
		}

		public void CopyTo(MyModel[] array, int arrayIndex)
		{
			items.CopyTo(array, arrayIndex);
		}

		public int Count
		{
			get { return items.Count; }
		}

		public bool IsReadOnly
		{
			get { return false; }
		}

		public bool Remove(MyModel item)
		{
			return items.Remove(item);
		}

		#endregion

		#region IEnumerable<MyModel> Members

		public IEnumerator<MyModel> GetEnumerator()
		{
			return items.GetEnumerator();
		}

		#endregion

		#region IEnumerable Members

		IEnumerator IEnumerable.GetEnumerator()
		{
			return items.GetEnumerator();
		}

		#endregion
	}
}
