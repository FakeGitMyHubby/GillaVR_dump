namespace UnityEngine.InputSystem.LowLevel;

public struct DeltaStateEvent : <>c__23<T>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_ValueData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public FourCC stateFormat; //Field offset: 0x14
	public uint stateOffset; //Field offset: 0x18
	[FixedBuffer(typeof(byte), 1)]
	internal <stateData>e__FixedBuffer stateData; //Field offset: 0x1C

	public void* deltaState
	{
		 get { } //Length: 8
	}

	public uint deltaStateSizeInBytes
	{
		 get { } //Length: 12
	}

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static DeltaStateEvent* From(InputEventPtr ptr) { }

	public static NativeArray<byte> From(InputControl control, out InputEventPtr eventPtr, Allocator allocator = null) { }

	internal static DeltaStateEvent* FromUnchecked(InputEventPtr ptr) { }

	public void* get_deltaState() { }

	public uint get_deltaStateSizeInBytes() { }

	public FourCC get_typeStatic() { }

	public InputEventPtr ToEventPtr() { }

}

