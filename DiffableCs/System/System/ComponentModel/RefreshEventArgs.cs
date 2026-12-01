namespace System.ComponentModel;

public class RefreshEventArgs : EventArgs
{
	private readonly object <ComponentChanged>k__BackingField; //Field offset: 0x10
	private readonly Type <TypeChanged>k__BackingField; //Field offset: 0x18

	public object ComponentChanged
	{
		 get { } //Length: 8
	}

	public Type TypeChanged
	{
		 get { } //Length: 8
	}

	public RefreshEventArgs(object componentChanged) { }

	public RefreshEventArgs(Type typeChanged) { }

	public object get_ComponentChanged() { }

	public Type get_TypeChanged() { }

}

