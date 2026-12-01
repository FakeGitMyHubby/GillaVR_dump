namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

public struct FixedAttachmentArray`1
{
	public static FixedAttachmentArray<T> Empty; //Field offset: 0x0
	public const int MaxAttachments = null; //Field offset: 0x0
	private T a0; //Field offset: 0x0
	private T a1; //Field offset: 0x0
	private T a2; //Field offset: 0x0
	private T a3; //Field offset: 0x0
	private T a4; //Field offset: 0x0
	private T a5; //Field offset: 0x0
	private T a6; //Field offset: 0x0
	private T a7; //Field offset: 0x0
	private int activeAttachments; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 8
	}

	public int size
	{
		 get { } //Length: 8
	}

	private static FixedAttachmentArray`1() { }

	public FixedAttachmentArray`1(int numAttachments) { }

	public FixedAttachmentArray`1(T[] attachments) { }

	public FixedAttachmentArray`1(NativeArray<T> attachments) { }

	public int Add(in T data) { }

	public void Clear() { }

	public T get_Item(int index) { }

	public int get_size() { }

}

