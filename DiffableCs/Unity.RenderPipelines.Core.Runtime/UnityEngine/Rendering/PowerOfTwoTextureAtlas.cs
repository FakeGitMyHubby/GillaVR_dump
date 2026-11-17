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

	[GenerateHLSL(0, True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@9fe9377312a8\\Runtime\\ShaderLibrary\\Sampling\\Hammersley.cs", needAccessors = False, generateCBuffer = True)]
	private struct Hammersley2dSeq256
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <hammersley2dSeq64>e__FixedBuffer
		{
			public float FixedElementField; //Field offset: 0x0

		}

		[FixedBuffer(typeof(float), 1024)]
		[HLSLArray(256, typeof(Vector4))]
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

	[Obsolete("AllocateTexture(CommandBuffer, ref Vector4, Texture, int, int, int) is obsolete, use AllocateTexture(CommandBuffer, ref Vector4, Texture, int, int, TextureIdentifier) instead.", True)]
	public override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID) { }

	private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType) { }

	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier textureIdentifier = null) { }

	[Obsolete("BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool ,TextureIdentifier ) instead.", True)]
	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	[Obsolete("BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool, int) is obsolete, use BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool ,TextureIdentifier ) instead.", True)]
	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	[Obsolete("BlitOctahedralTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitOctahedralTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool,TextureIdentifier  ) instead.", True)]
	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	[Obsolete("BlitOctahedralTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool, int) is obsolete, use BlitOctahedralTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool,TextureIdentifier  ) instead.", True)]
	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	[Obsolete("BlitTexture(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	[Obsolete("BlitTexture(CommandBuffer, Vector4, Texture, Vector4, bool, int) is obsolete, use BlitTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	[Obsolete("BlitTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	[Obsolete("BlitTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool, int) is obsolete, use BlitTextureMultiply(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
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

	[Obsolete("ReserveSpace with int id is obsolete, use the TextureIdentifier version instead.", True)]
	public bool ReserveSpace(int id, int width, int height) { }

	public bool ReserveSpace(TextureIdentifier identifier, int width, int height) { }

	public void ResetRequestedTexture() { }

	private void TextureSizeToPowerOfTwo(Texture texture, ref int width, ref int height) { }

}

