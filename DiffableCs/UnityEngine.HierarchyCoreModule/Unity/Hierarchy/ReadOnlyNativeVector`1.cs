namespace Unity.Hierarchy;

[DefaultMember("Item")]
[IsReadOnly]
internal struct ReadOnlyNativeVector`1
{
	private readonly nint m_Ptr; //Field offset: 0x0
	private readonly int m_Count; //Field offset: 0x0

	public ReadOnlyNativeVector`1(nint ptr, int size) { }

}

