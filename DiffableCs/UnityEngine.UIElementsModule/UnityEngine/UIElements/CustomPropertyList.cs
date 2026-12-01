namespace UnityEngine.UIElements;

internal struct CustomPropertyList : T
{
	private static readonly CustomPropertyList k_Uncreated; //Field offset: 0x0
	private static readonly Dictionary<string, int> k_PropertyIds; //Field offset: 0x8
	private static readonly Dictionary<int, string> k_PropertyNames; //Field offset: 0x10
	private static int s_NextId; //Field offset: 0x18
	private nint m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 60
	}

	public string Item
	{
		 set { } //Length: 124
	}

	private void _Acquire() { }

	private void _Create() { }

	private static CustomPropertyList() { }

	public CustomPropertyList Acquire() { }

	private bool ContainsKey(int id) { }

	public bool ContainsKey(string name) { }

	public void CopyFrom(CustomPropertyList other) { }

	public static CustomPropertyList Create() { }

	public void Dispose() { }

	public int get_Count() { }

	public bool IsCreated() { }

	public void Release() { }

	public void Remove(string name) { }

	private void Remove(int id) { }

	public void SafeRelease() { }

	public void set_Item(string name, StylePropertyValue value) { }

	public void SetValue(string name, StylePropertyValue value) { }

	private void SetValue(int id, nint inValue) { }

	public bool TryGetValue(string name, out StylePropertyValue value) { }

	private bool TryGetValue(int id, nint outValue) { }

}

