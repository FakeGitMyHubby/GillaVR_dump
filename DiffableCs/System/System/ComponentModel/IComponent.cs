namespace System.ComponentModel;

public interface IComponent : IEquatable<T>
{

	public event EventHandler Disposed
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public ISite Site
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void add_Disposed(EventHandler value) { }

	public ISite get_Site() { }

	public void remove_Disposed(EventHandler value) { }

	public void set_Site(ISite value) { }

}

