namespace UnityEngine.UIElements.UIR;

internal class DetachedAllocator
{
	private TempAllocator<Vertex> m_VertsPool; //Field offset: 0x10
	private TempAllocator<ushort> m_IndexPool; //Field offset: 0x18
	private bool m_Disposed; //Field offset: 0x20

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

}

