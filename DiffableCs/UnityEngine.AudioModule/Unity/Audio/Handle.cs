namespace Unity.Audio;

[NativeHeader("Modules/DSPGraph/Public/DSPGraphHandles.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.DSPGraphModule"})]
internal struct Handle : IEquatable<T>
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct Message
	{
		internal long TypeHash; //Field offset: 0x0
		internal void* Data; //Field offset: 0x8
		internal nint ManagedHandle; //Field offset: 0x10

	}

	[NativeDisableUnsafePtrRestriction]
	private nint m_Node; //Field offset: 0x0
	public int Version; //Field offset: 0x8

	internal Node* AtomicNode
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public bool ValidAndNotDisposed
	{
		[IsReadOnly]
		 get { } //Length: 92
	}

	[IsReadOnly]
	public void CheckValidOrThrow() { }

	[IsReadOnly]
	public bool Equals(Handle other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	internal Node* get_AtomicNode() { }

	[IsReadOnly]
	public bool get_ValidAndNotDisposed() { }

	[IsReadOnly]
	public override int GetHashCode() { }

}

