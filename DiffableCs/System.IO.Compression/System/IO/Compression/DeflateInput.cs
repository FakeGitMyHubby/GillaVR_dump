namespace System.IO.Compression;

internal sealed class DeflateInput
{
	private sealed class <>c__DisplayClass3_0
	{
		public AsyncCallback callback; //Field offset: 0x10
		public IAsyncResult asyncResult; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <InvokeCallbackWhenTaskCompletes>b__0() { }

	}

	private byte[] <Buffer>k__BackingField; //Field offset: 0x10
	private int <Count>k__BackingField; //Field offset: 0x18
	private int <StartIndex>k__BackingField; //Field offset: 0x1C

	internal byte[] Buffer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int Count
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int StartIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DeflateInput() { }

	internal void ConsumeBytes(int n) { }

	internal InputState DumpState() { }

	internal byte[] get_Buffer() { }

	internal int get_Count() { }

	internal int get_StartIndex() { }

	internal void RestoreState(InputState state) { }

	internal void set_Buffer(byte[] value) { }

	internal void set_Count(int value) { }

	internal void set_StartIndex(int value) { }

}

