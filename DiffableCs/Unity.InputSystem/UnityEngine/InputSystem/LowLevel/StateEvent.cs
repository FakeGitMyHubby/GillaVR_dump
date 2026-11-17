namespace UnityEngine.InputSystem.LowLevel;

public struct StateEvent : T
{
	public struct DeviceInfo
	{
		[SerializeField]
		internal int m_DeviceId; //Field offset: 0x0
		[SerializeField]
		internal string m_Layout; //Field offset: 0x8
		[SerializeField]
		internal FourCC m_StateFormat; //Field offset: 0x10
		[SerializeField]
		internal int m_StateSizeInBytes; //Field offset: 0x14
		[SerializeField]
		internal string m_FullLayoutJson; //Field offset: 0x18

		public int deviceId
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string layout
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public FourCC stateFormat
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int stateSizeInBytes
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int get_deviceId() { }

		public string get_layout() { }

		public FourCC get_stateFormat() { }

		public int get_stateSizeInBytes() { }

		public void set_deviceId(int value) { }

		public void set_layout(string value) { }

		public void set_stateFormat(FourCC value) { }

		public void set_stateSizeInBytes(int value) { }

	}

	public const int Type = null; //Field offset: 0x0
	internal const int kStateDataSizeToSubtract = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public FourCC stateFormat; //Field offset: 0x14
	[FixedBuffer(typeof(byte), 1)]
	internal <stateData>e__FixedBuffer stateData; //Field offset: 0x18

	public void* state
	{
		 get { } //Length: 8
	}

	public uint stateSizeInBytes
	{
		 get { } //Length: 12
	}

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static StateEvent* From(InputEventPtr ptr) { }

	public static NativeArray<byte> From(InputDevice device, out InputEventPtr eventPtr, Allocator allocator = null) { }

	private static NativeArray<byte> From(InputDevice device, out InputEventPtr eventPtr, Allocator allocator, bool useDefaultState) { }

	public static NativeArray<byte> FromDefaultStateFor(InputDevice device, out InputEventPtr eventPtr, Allocator allocator = null) { }

	internal static StateEvent* FromUnchecked(InputEventPtr ptr) { }

	public void* get_state() { }

	public uint get_stateSizeInBytes() { }

	public FourCC get_typeStatic() { }

	public static int GetEventSizeWithPayload() { }

	public TState GetState() { }

	public static TState GetState(InputEventPtr ptr) { }

	public InputEventPtr ToEventPtr() { }

}

