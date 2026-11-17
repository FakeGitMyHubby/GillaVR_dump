namespace Unity.Scripting;

internal static class Profiling
{
	[IsReadOnly]
	[NullableContext(0)]
	public struct ProfilerAuto : IEquatable<T>
	{
		private readonly nint ptr; //Field offset: 0x0

		internal ProfilerAuto(nint markerPtr) { }

		[NullableContext(1)]
		internal ProfilerAuto(nint markerPtr, string param) { }

		public void Dispose() { }

	}

	[IsReadOnly]
	public struct ProfilerCallbacks
	{
		public readonly nint profiler_marker_create; //Field offset: 0x0
		public readonly nint profiler_marker_begin_with_string; //Field offset: 0x8
		public readonly nint profiler_marker_begin; //Field offset: 0x10
		public readonly nint profiler_marker_end; //Field offset: 0x18

		public ProfilerCallbacks(nint profiler_marker_create, nint profiler_marker_begin_with_string, nint profiler_marker_begin, nint profiler_marker_end) { }

	}

	private static ProfilerCallbacks profilerCallbacks; //Field offset: 0x0

	public static void Initialize(ProfilerCallbacks callbacks) { }

}

