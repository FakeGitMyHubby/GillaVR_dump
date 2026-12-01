namespace Unity.Profiling;

public struct ProfilerRecorder : T
{
	public struct AutoScope : ItemPriority<__Canon, float>
	{
		internal readonly nint m_Ptr; //Field offset: 0x0

		internal AutoScope(nint markerPtr) { }

		public void Dispose() { }

	}

	internal enum ControlOptions : int
	{
		Start = null,
		Stop = null,
		Reset = null,
		Release = null,
		SetFilterToCurrentThread = null,
		SetToCollectFromAllThreads = null,
	}

	internal ulong handle; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 80
	}

	public bool IsRunning
	{
		 get { } //Length: 80
	}

	public long LastValue
	{
		 get { } //Length: 76
	}

	public bool Valid
	{
		 get { } //Length: 84
	}

	public ProfilerRecorder(ProfilerRecorderHandle statHandle, int capacity = null, ProfilerRecorderOptions options = null) { }

	private void CheckInitializedAndThrow() { }

	private static void Control(ProfilerRecorder handle, ControlOptions options) { }

	private static void Control_Injected(in ProfilerRecorder handle, ControlOptions options) { }

	private static ProfilerRecorder Create(ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options) { }

	private static void Create_Injected(in ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options, out ProfilerRecorder ret) { }

	public void Dispose() { }

	public int get_Count() { }

	public bool get_IsRunning() { }

	public long get_LastValue() { }

	public bool get_Valid() { }

	private static int GetCount(ProfilerRecorder handle, CountOptions countOptions) { }

	private static int GetCount_Injected(in ProfilerRecorder handle, CountOptions countOptions) { }

	private static long GetLastValue(ProfilerRecorder handle) { }

	private static long GetLastValue_Injected(in ProfilerRecorder handle) { }

	private static bool GetRunning(ProfilerRecorder handle) { }

	private static bool GetRunning_Injected(in ProfilerRecorder handle) { }

	public ProfilerRecorderSample GetSample(int index) { }

	private static ProfilerRecorderSample GetSampleInternal(ProfilerRecorder handle, int index) { }

	private static void GetSampleInternal_Injected(in ProfilerRecorder handle, int index, out ProfilerRecorderSample ret) { }

	private static bool GetValid(ProfilerRecorder handle) { }

	private static bool GetValid_Injected(in ProfilerRecorder handle) { }

	public void Start() { }

	public void Stop() { }

}

