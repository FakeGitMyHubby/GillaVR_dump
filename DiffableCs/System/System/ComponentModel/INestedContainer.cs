namespace System.ComponentModel;

public interface INestedContainer : IEqualityComparer<UnmanagedDataHandle>, T
{

	public IComponent Owner
	{
		 get { } //Length: 0
	}

	public IComponent get_Owner() { }

}

