namespace UnityEngine.UIElements.Layout;

internal struct LayoutNodeData
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Position>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public static LayoutNodeData Default; //Field offset: 0x0
	public FixedBuffer2<Length> ResolvedDimensions; //Field offset: 0x0
	private float TargetSize; //Field offset: 0x10
	public int ManagedOwnerIndex; //Field offset: 0x14
	public int LineIndex; //Field offset: 0x18
	public UnmanagedDataHandle Config; //Field offset: 0x1C
	public UnmanagedDataHandle Parent; //Field offset: 0x24
	public UnmanagedDataHandle NextChild; //Field offset: 0x2C
	public LayoutList<UnmanagedDataHandle> Children; //Field offset: 0x38
	private FlexStatus Status; //Field offset: 0x40

	public bool HasNewLayout
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool IsDirty
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public bool UsesBaseline
	{
		 set { } //Length: 32
	}

	public bool UsesMeasure
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	private static LayoutNodeData() { }

	public bool get_HasNewLayout() { }

	public bool get_IsDirty() { }

	public bool get_UsesMeasure() { }

	public void set_HasNewLayout(bool value) { }

	public void set_IsDirty(bool value) { }

	public void set_UsesBaseline(bool value) { }

	public void set_UsesMeasure(bool value) { }

}

