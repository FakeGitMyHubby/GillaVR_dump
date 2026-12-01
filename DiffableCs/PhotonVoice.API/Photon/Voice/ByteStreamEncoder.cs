namespace Photon.Voice;

public class ByteStreamEncoder : T, ParallelForJobStruct<InstancesToGPUIndicesJob>, T
{
	private static readonly ArraySegment<byte> EmptyBuffer; //Field offset: 0x0
	private Action<ArraySegment<byte>, FrameFlags> <Output>k__BackingField; //Field offset: 0x10

	public string Error
	{
		 get { } //Length: 64
	}

	public Action<ArraySegment<byte>, FrameFlags> Output
	{
		private get { } //Length: 8
		 set { } //Length: 8
	}

	private static ByteStreamEncoder() { }

	public ByteStreamEncoder() { }

	public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

	public void Dispose() { }

	public void EndOfStream() { }

	public string get_Error() { }

	private Action<ArraySegment<byte>, FrameFlags> get_Output() { }

	public T GetPlatformAPI() { }

	public void Input(byte[] buf) { }

	public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

}

