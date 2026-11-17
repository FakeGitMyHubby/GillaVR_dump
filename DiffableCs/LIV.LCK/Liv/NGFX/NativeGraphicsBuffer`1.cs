namespace Liv.NGFX;

public class NativeGraphicsBuffer`1 : IComparable<ValueTuple<T1>>
{
	public struct BufferCreateInfo
	{
		public static EventType eventType; //Field offset: 0x0
		private nint m_context; //Field offset: 0x0
		private nint m_handle; //Field offset: 0x0
		private int m_count; //Field offset: 0x0
		private int m_stride; //Field offset: 0x0
		private Target m_target; //Field offset: 0x0
		private uint m_out_id; //Field offset: 0x0

		public BufferCreateInfo(nint ctx, uint id, nint handle, int count, int stride, Target target) { }

		public uint id() { }

	}

	public struct RenderBufferCreateInfo
	{
		public static EventType eventType; //Field offset: 0x0
		private nint m_context; //Field offset: 0x0
		private nint m_handle; //Field offset: 0x8
		private int m_width; //Field offset: 0x10
		private int m_height; //Field offset: 0x14
		private int m_mips; //Field offset: 0x18
		private GraphicsFormat m_format; //Field offset: 0x1C
		private uint m_out_id; //Field offset: 0x20

		private static RenderBufferCreateInfo() { }

		public RenderBufferCreateInfo(nint ctx, uint id, nint handle, int width, int height, int mips, GraphicsFormat format) { }

		public uint id() { }

	}

	private GraphicsBuffer m_buffer; //Field offset: 0x0
	private uint m_id; //Field offset: 0x0
	private int m_count; //Field offset: 0x0
	private bool m_valid; //Field offset: 0x0
	private nint m_context; //Field offset: 0x0

	public GraphicsBuffer buffer
	{
		 get { } //Length: 8
	}

	public int count
	{
		 get { } //Length: 8
	}

	public uint id
	{
		 get { } //Length: 8
	}

	public NativeGraphicsBuffer`1(nint ctx, int count, Target target) { }

	public NativeGraphicsBuffer`1(nint ctx, int count, nint nativeBuffer, Target target) { }

	public NativeGraphicsBuffer`1(nint ctx, GraphicsBuffer buffer, Target target) { }

	public void BufferCopy(NativeGraphicsBuffer<T> dst, uint size) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public GraphicsBuffer get_buffer() { }

	public int get_count() { }

	public uint get_id() { }

	public static GraphicsBuffer op_Implicit(NativeGraphicsBuffer<T> o) { }

}

