namespace UnityEngine.Rendering;

public class Texture2DAtlas
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction<AtlasNode> <>9__6_0; //Field offset: 0x8
		public static UnityAction<AtlasNode> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__6_0(AtlasNode _) { }

		internal void <.ctor>b__6_1(AtlasNode _) { }

	}

	[IsReadOnly]
	public struct TextureIdentifier : T
	{
		internal readonly ulong value; //Field offset: 0x0

		public static TextureIdentifier None
		{
			 get { } //Length: 8
		}

		internal TextureIdentifier(ulong value) { }

		public bool Equals(TextureIdentifier other) { }

		public static TextureIdentifier get_None() { }

		public override int GetHashCode() { }

		public static bool op_Equality(TextureIdentifier left, TextureIdentifier right) { }

		public static bool op_Inequality(TextureIdentifier left, TextureIdentifier right) { }

	}

	private protected const int kGPUTexInvalid = null; //Field offset: 0x0
	private protected const int kGPUTexValidMip0 = null; //Field offset: 0x0
	private protected const int kGPUTexValidMipAll = null; //Field offset: 0x0
	private static readonly Vector4 fullScaleOffset; //Field offset: 0x0
	private static readonly int s_MaxMipLevelPadding; //Field offset: 0x10
	private protected RTHandle m_AtlasTexture; //Field offset: 0x10
	private protected int m_Width; //Field offset: 0x18
	private protected int m_Height; //Field offset: 0x1C
	private protected GraphicsFormat m_Format; //Field offset: 0x20
	private protected bool m_UseMipMaps; //Field offset: 0x24
	private bool m_IsAtlasTextureOwner; //Field offset: 0x25
	private AtlasAllocator m_AtlasAllocator; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"scaleOffset", "size"})]
	private Dictionary<TextureIdentifier, ValueTuple<Vector4, Vector2Int>> m_AllocationCache; //Field offset: 0x30
	private Dictionary<TextureIdentifier, int> m_IsGPUTextureUpToDate; //Field offset: 0x38
	private Dictionary<TextureIdentifier, int> m_TextureHashes; //Field offset: 0x40

	public RTHandle AtlasTexture
	{
		 get { } //Length: 8
	}

	public static int maxMipLevelPadding
	{
		 get { } //Length: 88
	}

	private static Texture2DAtlas() { }

	public Texture2DAtlas(int width, int height, GraphicsFormat format, FilterMode filterMode = null, bool powerOfTwoPadding = null, string name = null, bool useMipMap = null) { }

	public virtual bool AddTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture) { }

	[Obsolete("AllocateTexture(CommandBuffer, ref Vector4, Texture, int, int, int) is obsolete, use AllocateTexture(CommandBuffer, ref Vector4, Texture, int, int, TextureIdentifier) instead.", True)]
	public virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID) { }

	public virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, TextureIdentifier overrideIdentifier = null) { }

	public virtual bool AllocateTextureWithoutBlit(TextureIdentifier identifier, int width, int height, ref Vector4 scaleOffset) { }

	[Obsolete("AllocateTextureWithoutBlit(int, int, int, ref Vector4) is obsolete, use AllocateTextureWithoutBlit(TextureIdentifier, int, int, ref Vector4) instead.", True)]
	public virtual bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref Vector4 scaleOffset) { }

	public bool AllocateTextureWithoutBlit(Texture texture, int width, int height, ref Vector4 scaleOffset) { }

	private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType) { }

	public virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	[Obsolete("BlitCubeTexture2D(CommandBuffer, Vector4, Texture, int) is obsolete, use BlitCubeTexture2D(CommandBuffer, Vector4, Texture, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, int overrideInstanceID) { }

	[Obsolete("BlitCubeTexture2D(CommandBuffer, Vector4, Texture, bool blitMips, int ) is obsolete, use BlitCubeTexture2D(CommandBuffer, Vector4, Texture, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips, int overrideInstanceID) { }

	[Obsolete("BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool, int) is obsolete, use BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	[Obsolete("BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitOctahedralTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	[Obsolete("BlitTexture(CommandBuffer, Vector4, Texture, Vector4 , bool , int) is obsolete, use BlitTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID) { }

	[Obsolete("BlitTexture(CommandBuffer, Vector4, Texture, Vector4, int) is obsolete, use BlitTexture(CommandBuffer, Vector4, Texture, Vector4, bool, TextureIdentifier) instead.", True)]
	public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, int overrideInstanceID) { }

	public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = null, TextureIdentifier overrideIdentifier = null) { }

	public void ClearTarget(CommandBuffer cmd) { }

	internal bool EnsureTextureSlot(out bool isUploadNeeded, ref Vector4 scaleBias, TextureIdentifier key, int width, int height) { }

	public RTHandle get_AtlasTexture() { }

	public static int get_maxMipLevelPadding() { }

	internal Vector2Int GetCachedTextureSize(TextureIdentifier identifier) { }

	[Obsolete("GetCachedTextureSize(int) is obsolete, use GetCachedTextureSize(TextureIdentifier) instead.", True)]
	internal Vector2Int GetCachedTextureSize(int id) { }

	private protected int GetTextureHash(Texture textureA, Texture textureB) { }

	[Obsolete("int GetTextureID(Texture texture) is obsolete, use GetTextureIdentifier(Texture texture) instead.", True)]
	public int GetTextureID(Texture texture) { }

	[Obsolete("GetTextureID(Texture textureA, Texture textureB) is obsolete , use GetTextureIdentifier(Texture textureA, Texture textureB) instead.", True)]
	public int GetTextureID(Texture textureA, Texture textureB) { }

	public TextureIdentifier GetTextureIdentifier(Texture texture) { }

	public TextureIdentifier GetTextureIdentifier(Texture textureA, Texture textureB) { }

	private protected int GetTextureMipmapCount(int width, int height) { }

	private protected bool Is2D(Texture texture) { }

	public bool IsCached(out Vector4 scaleOffset, TextureIdentifier identifier) { }

	[Obsolete("IsCached(out Vector4, int) is obsolete, use IsCached(out Vector4, TextureIdentifier) instead.", True)]
	public bool IsCached(out Vector4 scaleOffset, int id) { }

	public bool IsCached(out Vector4 scaleOffset, Texture texture) { }

	public bool IsCached(out Vector4 scaleOffset, Texture textureA, Texture textureB) { }

	private protected bool IsSingleChannelBlit(Texture source, Texture destination) { }

	private protected void MarkGPUTextureInvalid(TextureIdentifier identifier) { }

	private protected void MarkGPUTextureValid(TextureIdentifier identifier, bool mipAreValid = null) { }

	public virtual bool NeedsUpdate(Texture texture, bool needMips = null) { }

	[Obsolete("NeedsUpdate(int, int, bool) is obsolete, use NeedsUpdate(TextureIdentifier, int, bool) instead.", True)]
	public virtual bool NeedsUpdate(int id, int updateCount, bool needMips) { }

	public virtual bool NeedsUpdate(TextureIdentifier identifier, int updateCount, bool needMips = null) { }

	public virtual bool NeedsUpdate(Texture textureA, Texture textureB, bool needMips = null) { }

	public void Release() { }

	public void ResetAllocator() { }

	public virtual bool UpdateTexture(CommandBuffer cmd, Texture oldTexture, Texture newTexture, ref Vector4 scaleOffset, Vector4 sourceScaleOffset, bool updateIfNeeded = null, bool blitMips = null) { }

	public virtual bool UpdateTexture(CommandBuffer cmd, Texture texture, ref Vector4 scaleOffset, bool updateIfNeeded = null, bool blitMips = null) { }

}

