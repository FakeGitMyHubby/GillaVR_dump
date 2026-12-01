namespace System.Collections.Generic;

public interface ICollection`1 : IEnumerable<ColliderDrawInfo>, T
{

	public int Count
	{
		 get { } //Length: 0
	}

	public bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public void Add(TKey item) { }

	public void Clear() { }

	public bool Contains(TKey item) { }

	public void CopyTo(TKey[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public bool Remove(TKey item) { }

}

