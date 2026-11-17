namespace UnityEngine.UIElements.UIR;

internal class VectorImageRenderInfoPool
{
	private struct Page
	{
		public ushort x; //Field offset: 0x0
		public ushort y; //Field offset: 0x2
		public int freeSlots; //Field offset: 0x4

	}


	public VectorImageRenderInfoPool() { }

}

