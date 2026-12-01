namespace UnityEngine.UIElements;

public interface INotifyBindablePropertyChanged
{

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

}

