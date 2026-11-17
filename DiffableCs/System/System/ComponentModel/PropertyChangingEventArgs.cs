namespace System.ComponentModel;

public class PropertyChangingEventArgs : EventArgs
{
	private readonly string _propertyName; //Field offset: 0x10

	public virtual string PropertyName
	{
		 get { } //Length: 8
	}

	public PropertyChangingEventArgs(string propertyName) { }

	public virtual string get_PropertyName() { }

}

