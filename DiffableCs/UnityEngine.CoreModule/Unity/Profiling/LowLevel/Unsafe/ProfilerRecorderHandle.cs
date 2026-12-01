namespace Unity.Profiling.LowLevel.Unsafe;

public struct ProfilerRecorderHandle
{
	internal readonly ulong handle; //Field offset: 0x0

	public bool Valid
	{
		 get { } //Length: 20
	}

	internal ProfilerRecorderHandle(ulong handle) { }

	public bool get_Valid() { }

	internal static ProfilerRecorderHandle GetByName__Unmanaged(ProfilerCategory category, byte* name, int nameLen) { }

	private static void GetByName__Unmanaged_Injected(in ProfilerCategory category, byte* name, int nameLen, out ProfilerRecorderHandle ret) { }

	public static ProfilerRecorderDescription GetDescription(ProfilerRecorderHandle handle) { }

	private static ProfilerRecorderDescription GetDescriptionInternal(ProfilerRecorderHandle handle) { }

	private static void GetDescriptionInternal_Injected(in ProfilerRecorderHandle handle, out ProfilerRecorderDescription ret) { }

}

