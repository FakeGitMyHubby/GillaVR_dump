namespace UnityEngine;

[IgnoredByDeepProfiler]
[NativeHeader("Modules/UI/Canvas.h")]
[StaticAccessor("UI::SystemProfilerApi", 2)]
public static class UISystemProfilerApi
{
	public delegate WillRenderCanvases
	{

		public WillRenderCanvases(object object, nint method) { }

		public virtual void Invoke() { }

	}


	public static void AddMarker(string name, Object obj) { }

	private static void AddMarker_Injected(ref ManagedSpanWrapper name, nint obj) { }

	public static void BeginSample(SampleType type) { }

	public static void EndSample(SampleType type) { }

}

