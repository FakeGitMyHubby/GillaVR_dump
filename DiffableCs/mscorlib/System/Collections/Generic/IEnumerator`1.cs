namespace System.Collections.Generic;

public interface IEnumerator`1 : IEnumerable<ConstructorInfo>, T
{

	public TValue Current
	{
		 get { } //Length: 0
	}

	public TValue get_Current() { }

}

