namespace UnityEngine.InputSystem.LowLevel;

public struct InputEventBuffer : T, <>c__3<T1, T2>, T, <>c__4<T>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <buffer>e__FixedBuffer
	{
		public char FixedElementField; //Field offset: 0x0

	}

	public const long BufferSizeUnknown = null; //Field offset: 0x0
	private NativeArray<byte> m_Buffer; //Field offset: 0x0
	private long m_SizeInBytes; //Field offset: 0x10
	private int m_EventCount; //Field offset: 0x18
	private bool m_WeOwnTheBuffer; //Field offset: 0x1C

	public InputEventPtr bufferPtr
	{
		 get { } //Length: 60
	}

	public long capacityInBytes
	{
		 get { } //Length: 76
	}

	public NativeArray<byte> data
	{
		 get { } //Length: 12
	}

	public int eventCount
	{
		 get { } //Length: 8
	}

	public long sizeInBytes
	{
		 get { } //Length: 8
	}

	public InputEventBuffer(InputEvent* eventPtr, int eventCount, int sizeInBytes = null, int capacityInBytes = null) { }

	public InputEventBuffer(NativeArray<byte> buffer, int eventCount, int sizeInBytes = null, bool transferNativeArrayOwnership = null) { }

	internal void AdvanceToNextEvent(ref InputEvent* currentReadPos, ref InputEvent* currentWritePos, ref int numEventsRetainedInBuffer, ref int numRemainingEvents, bool leaveEventInBuffer) { }

	public InputEvent* AllocateEvent(int sizeInBytes, int capacityIncrementInBytes = null, Allocator allocator = null) { }

	public void AppendEvent(InputEvent* eventPtr, int capacityIncrementInBytes = null, Allocator allocator = null) { }

	public InputEventBuffer Clone() { }

	public bool Contains(InputEvent* eventPtr) { }

	public void Dispose() { }

	public InputEventPtr get_bufferPtr() { }

	public long get_capacityInBytes() { }

	public NativeArray<byte> get_data() { }

	public int get_eventCount() { }

	public long get_sizeInBytes() { }

	public IEnumerator<InputEventPtr> GetEnumerator() { }

	public void Reset() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private object System.ICloneable.Clone() { }

}

