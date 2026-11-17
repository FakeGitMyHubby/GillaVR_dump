namespace UnityEngine.InputSystem.LowLevel;

[DefaultMember("Item")]
public class InputStateHistory : T, <GetOrLoadGlobalInstanceAsync>d__21<T>, T, <ReceiveAsyncPrivate>d__61<TWebSocketReceiveResultGetter, TWebSocketReceiveResult>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_StateWithoutControlIndex>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	private struct Enumerator : T, <Gen>d__9<__Il2CppInt32Enum>, T
	{
		private readonly InputStateHistory m_History; //Field offset: 0x0
		private int m_Index; //Field offset: 0x8

		public Record Current
		{
			 get { } //Length: 28
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 100
		}

		public Enumerator(InputStateHistory history) { }

		public void Dispose() { }

		public Record get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	protected internal struct RecordHeader
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <m_StateWithControlIndex>e__FixedBuffer
		{
			public byte FixedElementField; //Field offset: 0x0

		}

		internal struct DoubleBuffers
		{
			public void** deviceToBufferMapping; //Field offset: 0x0
			public int deviceCount; //Field offset: 0x8

			public bool valid
			{
				 get { } //Length: 16
			}

			public bool get_valid() { }

			public void* GetBackBuffer(int deviceIndex) { }

			public void* GetFrontBuffer(int deviceIndex) { }

			public void SetBackBuffer(int deviceIndex, void* ptr) { }

			public void SetFrontBuffer(int deviceIndex, void* ptr) { }

			public void SwapBuffers(int deviceIndex) { }

		}

		public const int kSizeWithControlIndex = null; //Field offset: 0x0
		public const int kSizeWithoutControlIndex = null; //Field offset: 0x0
		public double time; //Field offset: 0x0
		public uint version; //Field offset: 0x8
		public int controlIndex; //Field offset: 0xC
		[FixedBuffer(typeof(byte), 1)]
		private <m_StateWithoutControlIndex>e__FixedBuffer m_StateWithoutControlIndex; //Field offset: 0xC
		[FixedBuffer(typeof(byte), 1)]
		private <m_StateWithControlIndex>e__FixedBuffer m_StateWithControlIndex; //Field offset: 0x10

		public byte* statePtrWithControlIndex
		{
			 get { } //Length: 8
		}

		public byte* statePtrWithoutControlIndex
		{
			 get { } //Length: 8
		}

		public byte* get_statePtrWithControlIndex() { }

		public byte* get_statePtrWithoutControlIndex() { }

	}

	private const int kDefaultHistorySize = null; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Record> <onRecordAdded>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Func<InputControl, double, InputEventPtr, bool> <onShouldRecordStateChange>k__BackingField; //Field offset: 0x18
	internal InputControl[] m_Controls; //Field offset: 0x20
	internal int m_ControlCount; //Field offset: 0x28
	private NativeArray<byte> m_RecordBuffer; //Field offset: 0x30
	private int m_StateSizeInBytes; //Field offset: 0x40
	private int m_RecordCount; //Field offset: 0x44
	private int m_HistoryDepth; //Field offset: 0x48
	private int m_ExtraMemoryPerRecord; //Field offset: 0x4C
	internal int m_HeadIndex; //Field offset: 0x50
	internal uint m_CurrentVersion; //Field offset: 0x54
	private Nullable<InputUpdateType> m_UpdateMask; //Field offset: 0x58
	internal readonly bool m_AddNewControls; //Field offset: 0x60

	internal int bytesPerRecord
	{
		 get { } //Length: 84
	}

	public ReadOnlyArray<InputControl> controls
	{
		 get { } //Length: 104
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public int extraMemoryPerRecord
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public int historyDepth
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public Record Item
	{
		 get { } //Length: 268
		 set { } //Length: 308
	}

	public Action<Record> onRecordAdded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Func<InputControl, double, InputEventPtr, bool> onShouldRecordStateChange
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public InputUpdateType updateMask
	{
		 get { } //Length: 152
		 set { } //Length: 200
	}

	public uint version
	{
		 get { } //Length: 8
	}

	public InputStateHistory(IEnumerable<InputControl> controls) { }

	public InputStateHistory(InputControl control) { }

	public InputStateHistory(string path) { }

	public InputStateHistory(int maxStateSizeInBytes) { }

	public Record AddRecord(Record record) { }

	private void Allocate() { }

	protected internal RecordHeader* AllocateRecord(out int index) { }

	public void Clear() { }

	protected void Destroy() { }

	public void Dispose() { }

	protected override void Finalize() { }

	internal int get_bytesPerRecord() { }

	public ReadOnlyArray<InputControl> get_controls() { }

	public int get_Count() { }

	public int get_extraMemoryPerRecord() { }

	public int get_historyDepth() { }

	public Record get_Item(int index) { }

	[CompilerGenerated]
	public Action<Record> get_onRecordAdded() { }

	[CompilerGenerated]
	public Func<InputControl, double, InputEventPtr, bool> get_onShouldRecordStateChange() { }

	public InputUpdateType get_updateMask() { }

	public uint get_version() { }

	public IEnumerator<Record> GetEnumerator() { }

	protected internal RecordHeader* GetRecord(int index) { }

	internal RecordHeader* GetRecordUnchecked(int index) { }

	protected TValue ReadValue(RecordHeader* data) { }

	protected object ReadValueAsObject(RecordHeader* data) { }

	protected internal int RecordIndexToUserIndex(int index) { }

	public Record RecordStateChange(InputControl control, InputEventPtr eventPtr) { }

	public Record RecordStateChange(InputControl control, void* statePtr, double time) { }

	public void set_extraMemoryPerRecord(int value) { }

	public void set_historyDepth(int value) { }

	public void set_Item(int index, Record value) { }

	[CompilerGenerated]
	public void set_onRecordAdded(Action<Record> value) { }

	[CompilerGenerated]
	public void set_onShouldRecordStateChange(Func<InputControl, double, InputEventPtr, bool> value) { }

	public void set_updateMask(InputUpdateType value) { }

	public void StartRecording() { }

	public void StopRecording() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateChangeMonitor.NotifyControlStateChanged(InputControl control, double time, InputEventPtr eventPtr, long monitorIndex) { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateChangeMonitor.NotifyTimerExpired(InputControl control, double time, long monitorIndex, int timerIndex) { }

	protected internal int UserIndexToRecordIndex(int index) { }

}

