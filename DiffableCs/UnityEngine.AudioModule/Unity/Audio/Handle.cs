namespace Unity.Audio;

internal struct Handle : T
{
	public struct Message
	{
		internal long TypeHash; //Field offset: 0x0
		internal void* Data; //Field offset: 0x8
		internal nint ManagedHandle; //Field offset: 0x10

	}

	private nint m_Node; //Field offset: 0x0
	public int Version; //Field offset: 0x8

	internal Node* AtomicNode
	{
		 get { } //Length: 12
	}

	public bool ValidAndNotDisposed
	{
		 get { } //Length: 92
	}

	public void CheckValidOrThrow() { }

	public bool Equals(Handle other) { }

	public override bool Equals(object obj) { }

	internal Node* get_AtomicNode() { }

	public bool get_ValidAndNotDisposed() { }

	public override int GetHashCode() { }

}

