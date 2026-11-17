namespace System.Xml;

internal class CharEntityEncoderFallback : EncoderFallback
{
	private CharEntityEncoderFallbackBuffer fallbackBuffer; //Field offset: 0x10
	private int[] textContentMarks; //Field offset: 0x18
	private int endMarkPos; //Field offset: 0x20
	private int curMarkPos; //Field offset: 0x24
	private int startOffset; //Field offset: 0x28

	public override int MaxCharCount
	{
		 get { } //Length: 8
	}

	internal int StartOffset
	{
		 set { } //Length: 8
	}

	internal CharEntityEncoderFallback() { }

	internal bool CanReplaceAt(int index) { }

	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	public override int get_MaxCharCount() { }

	internal void Reset(int[] textContentMarks, int endMarkPos) { }

	internal void set_StartOffset(int value) { }

}

