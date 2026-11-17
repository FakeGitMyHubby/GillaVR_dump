namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[NativeClass("CustomPropertyList")]
[NativeHeader("Modules/UIElements/Core/Native/Style/CustomPropertyList.h")]
internal struct CustomPropertyList : T
{
	private static readonly CustomPropertyList k_Uncreated; //Field offset: 0x0
	private static readonly Dictionary<string, int> k_PropertyIds; //Field offset: 0x8
	private static readonly Dictionary<int, string> k_PropertyNames; //Field offset: 0x10
	private static int s_NextId; //Field offset: 0x18
	[NativeName("data")]
	private nint m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 60
	}

	public string Item
	{
		 set { } //Length: 124
	}

	[IsReadOnly]
	[NativeName("Acquire")]
	private void _Acquire() { }

	[NativeName("Create")]
	private void _Create() { }

	private static CustomPropertyList() { }

	[IsReadOnly]
	public CustomPropertyList Acquire() { }

	[IsReadOnly]
	private bool ContainsKey(int id) { }

	[IsReadOnly]
	public bool ContainsKey(string name) { }

	public void CopyFrom(CustomPropertyList other) { }

	public static CustomPropertyList Create() { }

	public void Dispose() { }

	public int get_Count() { }

	[IsReadOnly]
	public bool IsCreated() { }

	public void Release() { }

	[IsReadOnly]
	public void Remove(string name) { }

	[IsReadOnly]
	private void Remove(int id) { }

	public void SafeRelease() { }

	public void set_Item(string name, StylePropertyValue value) { }

	[IsReadOnly]
	public void SetValue(string name, StylePropertyValue value) { }

	[IsReadOnly]
	private void SetValue(int id, nint inValue) { }

	[IsReadOnly]
	public bool TryGetValue(string name, out StylePropertyValue value) { }

	[IsReadOnly]
	private bool TryGetValue(int id, nint outValue) { }

}

