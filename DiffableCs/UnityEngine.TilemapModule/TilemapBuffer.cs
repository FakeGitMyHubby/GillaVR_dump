//Type is in global namespace

internal struct TilemapBuffer : IEquatable<LifecycleScopeKey>
{
	private nint m_Buffer; //Field offset: 0x0
	private int m_Length; //Field offset: 0x8
	private Allocator m_Allocator; //Field offset: 0xC

	public void Dispose() { }

}

