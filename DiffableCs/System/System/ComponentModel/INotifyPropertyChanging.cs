namespace System.ComponentModel;

public interface INotifyPropertyChanging
{

	public event PropertyChangingEventHandler PropertyChanging
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public void add_PropertyChanging(PropertyChangingEventHandler value) { }

	public void remove_PropertyChanging(PropertyChangingEventHandler value) { }

}

