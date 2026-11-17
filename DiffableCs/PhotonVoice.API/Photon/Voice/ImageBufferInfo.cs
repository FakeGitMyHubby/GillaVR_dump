namespace Photon.Voice;

public struct ImageBufferInfo
{
	[CompilerGenerated]
	private sealed class <get_RemoteVoiceInfos>d__75 : T, IEnumerator<Column>, T, IEnumerator<CultureInfo>, T
	{
		private int <>1__state; //Field offset: 0x10
		private RemoteVoiceInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public VoiceClient <>4__this; //Field offset: 0x28
		private Enumerator<int, Dictionary<byte, RemoteVoice>> <>7__wrap1; //Field offset: 0x30
		private KeyValuePair<int, Dictionary<byte, RemoteVoice>> <playerVoices>5__3; //Field offset: 0x58
		private Enumerator<byte, RemoteVoice> <>7__wrap3; //Field offset: 0x68

		private RemoteVoiceInfo System.Collections.Generic.IEnumerator<Photon.Voice.RemoteVoiceInfo>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <get_RemoteVoiceInfos>d__75(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<RemoteVoiceInfo> System.Collections.Generic.IEnumerable<Photon.Voice.RemoteVoiceInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private RemoteVoiceInfo System.Collections.Generic.IEnumerator<Photon.Voice.RemoteVoiceInfo>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly int <Width>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Height>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly StrideSet <Stride>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ImageFormat <Format>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Rotation <Rotation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Flip <Flip>k__BackingField; //Field offset: 0x24

	public Flip Flip
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ImageFormat Format
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int Height
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public Rotation Rotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StrideSet Stride
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
	}

	public int Width
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public ImageBufferInfo(int width, int height, StrideSet stride, ImageFormat format) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Flip get_Flip() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ImageFormat get_Format() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Height() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Rotation get_Rotation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public StrideSet get_Stride() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Width() { }

	[CompilerGenerated]
	public void set_Flip(Flip value) { }

	[CompilerGenerated]
	public void set_Rotation(Rotation value) { }

}

