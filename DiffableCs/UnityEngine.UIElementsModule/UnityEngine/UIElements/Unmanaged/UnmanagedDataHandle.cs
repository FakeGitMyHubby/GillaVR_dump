namespace UnityEngine.UIElements.Unmanaged;

[IsReadOnly]
[NativeHeader("Modules/UIElements/Core/Native/Unmanaged/UnmanagedDataHandle.h")]
internal struct UnmanagedDataHandle
{
	[DefaultMember("Item")]
	private class UpdaterArray
	{
		private IVisualTreeUpdater[] m_VisualTreeUpdaters; //Field offset: 0x10

		public IVisualTreeUpdater Item
		{
			 get { } //Length: 48
			 set { } //Length: 104
		}

		public IVisualTreeUpdater Item
		{
			 get { } //Length: 48
		}

		public UpdaterArray() { }

		public IVisualTreeUpdater get_Item(VisualTreeUpdatePhase phase) { }

		public IVisualTreeUpdater get_Item(int index) { }

		public void set_Item(VisualTreeUpdatePhase phase, IVisualTreeUpdater value) { }

	}

	internal static readonly EqualityComparer k_EqualityComparer; //Field offset: 0x0
	public readonly int Index; //Field offset: 0x0
	public readonly int Version; //Field offset: 0x4

	public bool IsUndefined
	{
		 get { } //Length: 108
	}

	public static UnmanagedDataHandle Undefined
	{
		 get { } //Length: 8
	}

	private static UnmanagedDataHandle() { }

	internal UnmanagedDataHandle(int index, int version) { }

	public bool Equals(UnmanagedDataHandle other) { }

	public override bool Equals(object obj) { }

	public bool get_IsUndefined() { }

	public static UnmanagedDataHandle get_Undefined() { }

	public override int GetHashCode() { }

}

