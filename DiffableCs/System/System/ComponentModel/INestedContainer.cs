namespace System.ComponentModel;

public interface INestedContainer : T2, T
{

	public IComponent Owner
	{
		 get { } //Length: 0
	}

	public IComponent get_Owner() { }

}

