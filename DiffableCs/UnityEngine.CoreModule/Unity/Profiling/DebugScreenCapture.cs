namespace Unity.Profiling;

public struct DebugScreenCapture
{
	private NativeArray<byte> <RawImageDataReference>k__BackingField; //Field offset: 0x0
	private TextureFormat <ImageFormat>k__BackingField; //Field offset: 0x10
	private int <Width>k__BackingField; //Field offset: 0x14
	private int <Height>k__BackingField; //Field offset: 0x18

	public int Height
	{
		 set { } //Length: 8
	}

	public TextureFormat ImageFormat
	{
		 set { } //Length: 8
	}

	public NativeArray<byte> RawImageDataReference
	{
		 set { } //Length: 8
	}

	public int Width
	{
		 set { } //Length: 8
	}

	public void set_Height(int value) { }

	public void set_ImageFormat(TextureFormat value) { }

	public void set_RawImageDataReference(NativeArray<byte> value) { }

	public void set_Width(int value) { }

}

