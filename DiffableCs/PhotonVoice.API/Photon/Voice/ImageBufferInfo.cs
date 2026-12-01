namespace Photon.Voice;

public struct ImageBufferInfo
{
	private sealed class <get_RemoteVoiceInfos>d__75 : PlayFabRequestEvent<ApplyToGroupRequest>, T, PlayFabRequestEvent<ApplyToGroupRequest>, T, PlayFabRequestEvent<AttributeInstallRequest>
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <get_RemoteVoiceInfos>d__75(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<RemoteVoiceInfo> System.Collections.Generic.IEnumerable<Photon.Voice.RemoteVoiceInfo>.GetEnumerator() { }

		private RemoteVoiceInfo System.Collections.Generic.IEnumerator<Photon.Voice.RemoteVoiceInfo>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly int <Width>k__BackingField; //Field offset: 0x0
	private readonly int <Height>k__BackingField; //Field offset: 0x4
	private readonly StrideSet <Stride>k__BackingField; //Field offset: 0x8
	private readonly ImageFormat <Format>k__BackingField; //Field offset: 0x1C
	private Rotation <Rotation>k__BackingField; //Field offset: 0x20
	private Flip <Flip>k__BackingField; //Field offset: 0x24

	public Flip Flip
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ImageFormat Format
	{
		 get { } //Length: 8
	}

	public int Height
	{
		 get { } //Length: 8
	}

	public Rotation Rotation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StrideSet Stride
	{
		 get { } //Length: 20
	}

	public int Width
	{
		 get { } //Length: 8
	}

	public ImageBufferInfo(int width, int height, StrideSet stride, ImageFormat format) { }

	public Flip get_Flip() { }

	public ImageFormat get_Format() { }

	public int get_Height() { }

	public Rotation get_Rotation() { }

	public StrideSet get_Stride() { }

	public int get_Width() { }

	public void set_Flip(Flip value) { }

	public void set_Rotation(Rotation value) { }

}

