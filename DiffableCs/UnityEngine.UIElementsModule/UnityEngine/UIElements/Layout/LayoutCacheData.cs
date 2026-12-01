namespace UnityEngine.UIElements.Layout;

internal struct LayoutCacheData
{
	public static LayoutCacheData Default; //Field offset: 0x0
	public LayoutCachedMeasurement CachedLayout; //Field offset: 0x0

	private static LayoutCacheData() { }

	public void ClearCachedMeasurements() { }

	private static void ClearCachedMeasurements(void* LayoutCacheData) { }

	public int MeasurementCacheCount() { }

	public override string ToString() { }

}

