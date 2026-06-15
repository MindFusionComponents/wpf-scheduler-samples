//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Collections.Specialized;
using System.Collections;

namespace MindFusion.DataViews.Wpf.Samples.CS.ModelAdapter
{
	/// <summary>
	/// An adapter class that wraps a ModelCollection instance to provide IList implementation
	/// and property change notifications to a ViewModel.
	/// </summary>
	public class ModelCollectionAdapter : IList, INotifyCollectionChanged, INotifyPropertyChanged
	{
		private ModelCollection modelCollection;
		private List<MyModelAdapter> internalList;

		public ModelCollectionAdapter(ModelCollection sourceCollection)
		{
			modelCollection = sourceCollection;
			internalList = new List<MyModelAdapter>();
			foreach (var m in sourceCollection)
			{
				internalList.Add(new MyModelAdapter(m));
			}
		}

		#region IList Members

		public int Add(object value)
		{
			if (!(value is MyModelAdapter))
				return -1;
			MyModelAdapter val = value as MyModelAdapter;
			internalList.Add(val);
			modelCollection.Add(val.Model);
			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(
				NotifyCollectionChangedAction.Add, val, internalList.IndexOf(val)));
			return internalList.IndexOf(val);
		}

		public void Clear()
		{
			internalList.Clear();
			modelCollection.Clear();

			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(
				NotifyCollectionChangedAction.Reset));
		}

		public bool Contains(object value)
		{
			if (!(value is MyModelAdapter))
				return false;
			return internalList.Contains(value as MyModelAdapter);
		}

		public int IndexOf(object value)
		{
			if (!(value is MyModelAdapter))
				return -1;
			return internalList.IndexOf(value as MyModelAdapter);
		}

		public void Insert(int index, object value)
		{
			if (!(value is MyModelAdapter))
				throw new NotImplementedException();
			MyModelAdapter val = value as MyModelAdapter;
			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(
				NotifyCollectionChangedAction.Add, val, internalList.IndexOf(val)));
			internalList.Insert(index, val);
			modelCollection.Insert(index, val.Model);
		}

		public bool IsFixedSize
		{
			get { return false; }
		}

		public bool IsReadOnly
		{
			get { return false; }
		}

		public void Remove(object value)
		{
			if (!(value is MyModelAdapter))
				throw new NotImplementedException();
			MyModelAdapter val = value as MyModelAdapter;
			if (internalList.Remove(val))
			{
				OnPropertyChanged(new PropertyChangedEventArgs("Count"));
				OnCollectionChanged(new NotifyCollectionChangedEventArgs(
					NotifyCollectionChangedAction.Remove, val));
				modelCollection.Remove(val.Model);
			}
		}

		public void RemoveAt(int index)
		{
			MyModelAdapter val = internalList[index];
			if (val != null)
			{
				modelCollection.RemoveAt(index);
				internalList.RemoveAt(index);
				OnPropertyChanged(new PropertyChangedEventArgs("Count"));
				OnCollectionChanged(new NotifyCollectionChangedEventArgs(
					NotifyCollectionChangedAction.Remove, val, index));
			}
		}

		public object this[int index]
		{
			get
			{
				return internalList[index];
			}
			set
			{
				if (!(value is MyModelAdapter))
					throw new NotImplementedException();
				var oldValue = internalList[index];
				internalList[index] = (value as MyModelAdapter);
				modelCollection[index] = (value as MyModelAdapter).Model;
				OnCollectionChanged(new NotifyCollectionChangedEventArgs(
					NotifyCollectionChangedAction.Replace, oldValue, (value as MyModelAdapter), index));
			}
		}

		#endregion

		#region ICollection Members

		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		public int Count
		{
			get { return internalList.Count; }
		}

		public bool IsSynchronized
		{
			get { return true; }
		}

		public object SyncRoot
		{
			get { throw new NotImplementedException(); }
		}

		#endregion

		#region IEnumerable Members

		public IEnumerator GetEnumerator()
		{
			return ((IEnumerable<MyModelAdapter>)internalList).GetEnumerator();
		}

		#endregion

		#region INotifyCollectionChanged Members

		public event NotifyCollectionChangedEventHandler CollectionChanged;

		protected void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			if (CollectionChanged != null)
				CollectionChanged(this, e);
		}

		#endregion

		#region INotifyPropertyChanged Members

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (PropertyChanged != null)
				PropertyChanged(this, e);
		}

		#endregion
	}
}
