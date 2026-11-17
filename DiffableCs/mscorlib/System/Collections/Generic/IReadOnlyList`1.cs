namespace System.Collections.Generic;

[DefaultMember("Item")]
public interface IReadOnlyList`1 : T, T, K
{

	public T Item
	{
		 get { } //Length: 0
	}

	public T get_Item(int index) { }

}

