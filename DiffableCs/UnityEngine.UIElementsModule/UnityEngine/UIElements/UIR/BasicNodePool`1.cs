namespace UnityEngine.UIElements.UIR;

internal class BasicNodePool`1
{
	private struct RawTexture
	{
		public Color32[] rgba; //Field offset: 0x0
		public int width; //Field offset: 0x8
		public int height; //Field offset: 0xC

		public void WriteRawFloat4Packed(float f0, float f1, float f2, float f3, int destX, int destY) { }

		public void WriteRawInt2Packed(int v0, int v1, int destX, int destY) { }

	}


	public BasicNodePool`1() { }

	private static BasicNode<T> Create() { }

	private static void Reset(BasicNode<T> node) { }

}

