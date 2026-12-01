namespace System.ComponentModel;

public interface ISupportInitializeNotification : IEqualityComparer<StunServer>
{

	public event EventHandler Initialized
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public void add_Initialized(EventHandler value) { }

	public bool get_IsInitialized() { }

	public void remove_Initialized(EventHandler value) { }

}

