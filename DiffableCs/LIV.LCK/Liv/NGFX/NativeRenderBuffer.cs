namespace Liv.NGFX;

public class NativeRenderBuffer : List<string>
{
	public enum Format : int
	{
		RGBA = null,
		Depth = null,
	}

	public struct TextureCreateInfo
	{
		public static EventType eventType; //Field offset: 0x0
		private nint m_context; //Field offset: 0x0
		private nint m_handle; //Field offset: 0x8
		private int m_width; //Field offset: 0x10
		private int m_height; //Field offset: 0x14
		private Format m_format; //Field offset: 0x18
		private uint m_out_id; //Field offset: 0x1C

		private static TextureCreateInfo() { }

		public TextureCreateInfo(nint ctx, uint id, nint handle, int width, int height, Format format) { }

		public uint id() { }

	}

	private RenderBuffer m_buffer; //Field offset: 0x10
	private uint m_id; //Field offset: 0x20
	private int m_mips; //Field offset: 0x24
	private bool m_valid; //Field offset: 0x28
	private nint m_context; //Field offset: 0x30

	public RenderBuffer buffer
	{
		 get { } //Length: 12
	}

	public uint id
	{
		 get { } //Length: 8
	}

	public NativeRenderBuffer(nint ctx, RenderBuffer rb, int width, int height, int mips, GraphicsFormat format) { }

	public NativeRenderBuffer(nint ctx, RenderBuffer rb, nint texturePtr, int width, int height, int mips, GraphicsFormat format) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public RenderBuffer get_buffer() { }

	public uint get_id() { }

	public static RenderBuffer op_Implicit(NativeRenderBuffer o) { }

}

