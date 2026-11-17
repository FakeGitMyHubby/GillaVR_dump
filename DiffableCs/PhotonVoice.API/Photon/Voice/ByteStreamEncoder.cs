namespace Photon.Voice;

public class ByteStreamEncoder : IEnumerator<IProperty<TContainer>>, T, IEnumerator<IProperty<KeyValuePair<TKey, TValue>>>
{
	private static readonly ArraySegment<byte> EmptyBuffer; //Field offset: 0x0
	[CompilerGenerated]
	private Action<ArraySegment<byte>, FrameFlags> <Output>k__BackingField; //Field offset: 0x10

	public string Error
	{
		 get { } //Length: 64
	}

	public Action<ArraySegment<byte>, FrameFlags> Output
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static ByteStreamEncoder() { }

	public ByteStreamEncoder() { }

	public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

	public void Dispose() { }

	public void EndOfStream() { }

	public string get_Error() { }

	[CompilerGenerated]
	private Action<ArraySegment<byte>, FrameFlags> get_Output() { }

	public I GetPlatformAPI() { }

	public void Input(byte[] buf) { }

	[CompilerGenerated]
	public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

}

