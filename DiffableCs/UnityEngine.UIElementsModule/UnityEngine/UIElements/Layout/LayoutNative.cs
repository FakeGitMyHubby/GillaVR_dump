namespace UnityEngine.UIElements.Layout;

internal static class LayoutNative
{
	private struct Data
	{
		public int Capacity; //Field offset: 0x0
		public int Count; //Field offset: 0x0
		public T* Values; //Field offset: 0x0

	}

	internal enum LayoutLogEventType : int
	{
		None = null,
		Error = null,
		Measure = null,
		Layout = null,
		CacheUsage = null,
		BeginLayout = null,
		EndLayout = null,
	}

	private static Action<LayoutLogData> onLayoutLog; //Field offset: 0x0

	internal static void CalculateLayout(nint node, float parentWidth, float parentHeight, int parentDirection, nint state, nint exceptionGCHandle) { }

	private static void LayoutLog_Internal(nint nodePtr, LayoutLogEventType type, string message) { }

}

