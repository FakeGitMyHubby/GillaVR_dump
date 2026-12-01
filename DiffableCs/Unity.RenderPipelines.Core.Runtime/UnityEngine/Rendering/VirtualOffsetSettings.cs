namespace UnityEngine.Rendering;

internal struct VirtualOffsetSettings
{
	internal const int kPhysicsDefaultRaycastLayers = null; //Field offset: 0x0
	public bool useVirtualOffset; //Field offset: 0x0
	public float validityThreshold; //Field offset: 0x4
	public float outOfGeoOffset; //Field offset: 0x8
	public float searchMultiplier; //Field offset: 0xC
	public float rayOriginBias; //Field offset: 0x10
	public LayerMask collisionMask; //Field offset: 0x14

	internal void SetDefaults() { }

	internal void UpgradeFromTo(SettingsVersion from, SettingsVersion to) { }

}

