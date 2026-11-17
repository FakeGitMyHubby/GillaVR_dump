namespace UnityEngine.Profiling;

[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
[NativeHeader("Runtime/Profiler/Marker.h")]
[UsedByNativeCode]
public sealed class CustomSampler : Sampler
{
	private class Enumerator : T
	{
		private Transform outer; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 28
		}

		internal Enumerator(Transform outer) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	internal static CustomSampler s_InvalidCustomSampler; //Field offset: 0x0

	private static CustomSampler() { }

	internal CustomSampler() { }

	private CustomSampler(nint ptr) { }

	public static CustomSampler Create(string name, bool collectGpuData = null) { }

}

