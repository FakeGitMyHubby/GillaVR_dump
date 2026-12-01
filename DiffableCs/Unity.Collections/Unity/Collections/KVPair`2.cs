namespace Unity.Collections;

public struct KVPair`2
{
	internal HashMapHelper<T>* m_Data; //Field offset: 0x0
	internal int m_Index; //Field offset: 0x0
	internal int m_Next; //Field offset: 0x0

	public T Key
	{
		 get { } //Length: 48
	}

	public static KVPair<T, T> Null
	{
		 get { } //Length: 12
	}

	public T Value
	{
		 get { } //Length: 72
	}

	public T get_Key() { }

	public static KVPair<T, T> get_Null() { }

	public T get_Value() { }

	public bool GetKeyValue(out T key, out T value) { }

}

