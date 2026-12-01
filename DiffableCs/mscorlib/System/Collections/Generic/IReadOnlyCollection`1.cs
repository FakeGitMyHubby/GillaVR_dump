namespace System.Collections.Generic;

public interface IReadOnlyCollection`1 : T, IEnumerable<DelaunayTriangle>
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

}

