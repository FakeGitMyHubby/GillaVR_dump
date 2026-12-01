namespace System.ComponentModel;

public interface INotifyPropertyChanged
{

	public event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

}

