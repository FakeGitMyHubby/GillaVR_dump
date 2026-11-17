namespace Liv.NGFX;

public class NativeTexture : IComparable<FixedList64Bytes<T>>
{
	public enum Format : int
	{
		RGBA = null,
		Depth = null,
	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private Texture2D m_texture; //Field offset: 0x10
	private uint m_id; //Field offset: 0x18
	private bool m_valid; //Field offset: 0x1C
	private nint m_context; //Field offset: 0x20

	public uint id
	{
		 get { } //Length: 8
	}

	public Texture2D texture
	{
		 get { } //Length: 8
	}

	public NativeTexture(nint ctx, int width, int height, Format format) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public TextureFormat FormatToUnity(Format fmt) { }

	public uint get_id() { }

	public Texture2D get_texture() { }

	public static Texture2D op_Implicit(NativeTexture o) { }

}

