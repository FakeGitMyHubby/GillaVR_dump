namespace UnityEngine.UIElements.UIR;

internal class ShaderInfoStorage`1 : BaseShaderInfoStorage
{
	private readonly int m_InitialSize; //Field offset: 0x0
	private readonly int m_MaxSize; //Field offset: 0x0
	private readonly TextureFormat m_Format; //Field offset: 0x0
	private readonly Func<Color, T> m_Convert; //Field offset: 0x0
	private UIRAtlasAllocator m_Allocator; //Field offset: 0x0
	private Texture2D m_Texture; //Field offset: 0x0
	private NativeArray<T> m_Texels; //Field offset: 0x0

	public override Texture2D texture
	{
		 get { } //Length: 8
	}

	public ShaderInfoStorage`1(TextureFormat format, Func<Color, T> convert, int initialSize = null, int maxSize = null) { }

	public override bool AllocateRect(int width, int height, out RectInt uvs) { }

	private static void CpuBlit(NativeArray<T> src, int srcWidth, int srcHeight, NativeArray<T> dst, int dstWidth, int dstHeight) { }

	private void CreateOrExpandTexture() { }

	protected override void Dispose(bool disposing) { }

	public override Texture2D get_texture() { }

	public override void SetTexel(int x, int y, Color color) { }

	public override void UpdateTexture() { }

}

