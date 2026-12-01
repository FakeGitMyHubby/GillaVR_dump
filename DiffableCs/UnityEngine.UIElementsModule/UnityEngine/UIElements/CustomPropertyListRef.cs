namespace UnityEngine.UIElements;

internal struct CustomPropertyListRef
{
	private readonly CustomPropertyList m_Self; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 136
	}

	public CustomPropertyListRef(CustomPropertyList self) { }

	public bool ContainsKey(string name) { }

	public int get_Count() { }

	public static CustomPropertyListRef op_Implicit(CustomPropertyList list) { }

	public void Remove(string name) { }

	public bool TryGetValue(string name, out StylePropertyValue value) { }

}

