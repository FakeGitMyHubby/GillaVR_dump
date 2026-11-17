namespace UnityEngine.InputSystem.XR.Haptics;

public struct SendBufferedHapticCommand : T12
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public XRLayoutBuilder layout; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal InputControlLayout <OnFindLayoutForDevice>b__0() { }

	}

	private const int kMaxHapticBufferSize = null; //Field offset: 0x0
	private const int kSize = null; //Field offset: 0x0
	private InputDeviceCommand baseCommand; //Field offset: 0x0
	private int channel; //Field offset: 0x8
	private int bufferSize; //Field offset: 0xC
	[FixedBuffer(typeof(byte), 1024)]
	private <buffer>e__FixedBuffer buffer; //Field offset: 0x10

	private static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static SendBufferedHapticCommand Create(byte[] rumbleBuffer) { }

	private static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

