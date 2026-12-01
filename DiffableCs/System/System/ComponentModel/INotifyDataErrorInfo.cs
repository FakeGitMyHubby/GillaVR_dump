namespace System.ComponentModel;

public interface INotifyDataErrorInfo
{

	public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public bool HasErrors
	{
		 get { } //Length: 0
	}

	public void add_ErrorsChanged(EventHandler<DataErrorsChangedEventArgs> value) { }

	public bool get_HasErrors() { }

	public IEnumerable GetErrors(string propertyName) { }

	public void remove_ErrorsChanged(EventHandler<DataErrorsChangedEventArgs> value) { }

}

