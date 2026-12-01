namespace UnityEngine.Rendering;

public class PowerOfTwoTextureAtlas : Texture2DAtlas
{
	private enum BlitType : int
	{
		Padding = null,
		PaddingMultiply = null,
		OctahedralPadding = null,
		OctahedralPaddingMultiply = null,
	}

	private struct Hammersley2dSeq256
	{
		public struct <hammersley2dSeq64>e__FixedBuffer
		{
			public float FixedElementField; //Field offset: 0x0

		}

		public <hammersley2dSeq256>e__FixedBuffer hammersley2dSeq256; //Field offset: 0x0

	}

	private const float k_MipmapFactorApprox = null; //Field offset: 0x0
	private readonly int m_MipPadding; //Field offset: 0x48
	private Dictionary<TextureIdentifier, Vector2Int> m_RequestedTextures; //Field offset: 0x50

	public int mipPadding
	{
		 get { } //Length: 8
	}

	public PowerOfTwoTextureAtlas(int size, int mipPadding, GraphicsFormat format, FilterMode filterMode = null, string name = null, bool useMipMap = null) { }

	public override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, TextureIdentifier overrideIdentifier = null) { }

	public override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID) { }

	private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType) { }

	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier textureIdentifier = null) { }

	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public int get_mipPadding() { }

	public static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, GraphicsFormat format) { }

	public static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, GraphicsFormat format) { }

	public Vector4 GetPayloadScaleOffset(Texture texture, in Vector4 scaleOffset) { }

	public static Vector4 GetPayloadScaleOffset(in Vector2 textureSize, in Vector2 paddingSize, in Vector4 scaleOffset) { }

	private Vector2 GetPowerOfTwoTextureSize(Texture texture) { }

	private int GetTexturePadding() { }

	public bool RelayoutEntries() { }

	public bool ReserveSpace(Texture texture) { }

	public bool ReserveSpace(Texture texture, int width, int height) { }

	public bool ReserveSpace(Texture textureA, Texture textureB, int width, int height) { }

	public bool ReserveSpace(int id, int width, int height) { }

	public bool ReserveSpace(TextureIdentifier identifier, int width, int height) { }

	public void ResetRequestedTexture() { }

	private void TextureSizeToPowerOfTwo(Texture texture, ref int width, ref int height) { }

}

