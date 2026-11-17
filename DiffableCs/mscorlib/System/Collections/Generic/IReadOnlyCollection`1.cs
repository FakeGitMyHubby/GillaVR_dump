namespace System.Collections.Generic;

public interface IReadOnlyCollection`1 : T, T
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

}

