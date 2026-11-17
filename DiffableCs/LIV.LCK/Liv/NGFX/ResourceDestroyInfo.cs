namespace Liv.NGFX;

public struct ResourceDestroyInfo
{
	public static EventType eventType; //Field offset: 0x0
	private nint m_context; //Field offset: 0x0
	private uint m_id; //Field offset: 0x8

	private static ResourceDestroyInfo() { }

	public ResourceDestroyInfo(nint ctx, uint id) { }

}

