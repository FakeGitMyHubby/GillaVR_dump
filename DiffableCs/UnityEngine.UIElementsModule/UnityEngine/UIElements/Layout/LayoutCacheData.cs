namespace UnityEngine.UIElements.Layout;

[NativeHeader("Modules/UIElements/Core/Layout/Native/LayoutNative.h")]
internal struct LayoutCacheData
{
	public static LayoutCacheData Default; //Field offset: 0x0
	public LayoutCachedMeasurement CachedLayout; //Field offset: 0x0

	private static LayoutCacheData() { }

	public void ClearCachedMeasurements() { }

	private static void ClearCachedMeasurements(void* LayoutCacheData) { }

	[IsReadOnly]
	public int MeasurementCacheCount() { }

	[IsReadOnly]
	public override string ToString() { }

}

