namespace Fusion.Photon.Realtime;

internal static class FusionRealtimeProxy
{
	private const float REGION_INFO_CACHE_TIME = null; //Field offset: 0x0
	private static float _lastRegionRequestTime; //Field offset: 0x0
	private static List<RegionInfo> _cachedRegionInfo; //Field offset: 0x8

	[AsyncStateMachine(typeof(<GetEnabledRegions>d__3))]
	[DebuggerStepThrough]
	internal static Task<List<RegionInfo>> GetEnabledRegions(string appId, CancellationToken cancellationToken) { }

}

