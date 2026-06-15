//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;


namespace MindFusion.Scheduling.Wpf.Samples.CS.CustomItemTemplates
{
	public class MyAppointmentPresenter : ItemPresenter
	{
		public MyAppointmentPresenter(Calendar calendar)
			: base(calendar)
		{
			this.DefaultStyleKey = typeof(MyAppointmentPresenter);

			calendar.ItemCreating += (s, e) =>
			{
				if (descriptionEdit != null && descriptionEdit.IsFocused)
					e.Confirm = false;
			};
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();

			Button deleteButton = GetTemplateChild("deleteButton") as Button;
			if (deleteButton != null)
			{
				deleteButton.Click += (s, e) =>
				{
					if (MessageBox.Show("Are you sure you want to delete this item?",
						"Confirm Delete", MessageBoxButton.OKCancel) != MessageBoxResult.Cancel)
					{
						if (Item.RecurrenceState == RecurrenceState.None)
							Calendar.Schedule.Items.Remove(Item);
						else
							Item.Recurrence.MarkException(Item, true);
					}
				};
			}

			ScrollViewer descriptionEditViewer = GetTemplateChild("DescriptionEditViewer") as ScrollViewer;

			descriptionEdit = GetTemplateChild("DescriptionEdit") as TextBox;
			if (descriptionEdit != null)
			{
				descriptionEdit.KeyDown += (s, e) =>
				{
					if (e.Key == Key.Enter)
						Item.DescriptionText = descriptionEdit.Text;
					if (e.Key == Key.Enter || e.Key == Key.Escape)
					{
						descriptionEditViewer.Visibility = Visibility.Collapsed;
					}
				};
				descriptionEditViewer.Loaded += (s, e) =>
				{
					if (descriptionEditViewer.IsVisible)
						descriptionEdit.Focus();
				};
				descriptionEdit.GotFocus += (s, e) =>
				{
					descriptionEdit.SelectAll();
				};
				descriptionEdit.LostFocus += (s, e) =>
				{
					Item.DescriptionText = descriptionEdit.Text;
					descriptionEditViewer.Visibility = Visibility.Collapsed;
				};
			}

			ScrollViewer descriptionViewer = GetTemplateChild("DescriptionViewer") as ScrollViewer;
			if (descriptionViewer != null)
			{
				((FrameworkElement)descriptionViewer.GetValue(ScrollViewer.ContentProperty)).MouseLeftButtonUp += (s, e) =>
				{
					if (descriptionEdit != null)
					{
						descriptionEditViewer.Visibility = Visibility.Visible;
						descriptionEdit.Text = Item.DescriptionText;
						descriptionEdit.Focus();
					}
				};
			}

			Image reminder = GetTemplateChild("Reminder") as Image;
			if (reminder != null)
			{
				reminder.MouseLeftButtonDown += (s, e) =>
				{
					// TODO: Display a reminder editing dialog?
					e.Handled = true;
					MessageBox.Show("Reminder!");
				};
			}
		}


		public Thickness ItemMargin
		{
			get { return (Thickness)GetValue(ItemMarginProperty); }
			set { SetValue(ItemMarginProperty, value); }
		}

		protected override void OnOrientationChanged(Orientation oldOrientation, Orientation newOrientation)
		{
			base.OnOrientationChanged(oldOrientation, newOrientation);

			if (newOrientation == Orientation.Horizontal)
				ItemMargin = new Thickness(5, 0, 5, 0);
			else
				ItemMargin = new Thickness(0, 5, 0, 5);
		}

		public static readonly DependencyProperty ItemMarginProperty =
			DependencyProperty.Register("ItemMargin", typeof(Thickness),
			typeof(MyAppointmentPresenter), new PropertyMetadata(new Thickness(0)));


		private TextBox descriptionEdit;
	}
}
