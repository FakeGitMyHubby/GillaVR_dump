namespace UnityEngine.AI;

[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[NativeHeader("Modules/AI/NavMeshManager.h")]
[StaticAccessor("NavMeshBindings", 2)]
public static class NavMesh
{
	[AutoStaticsCleanupOnCodeReload]
	public static OnNavMeshPreUpdate onPreUpdate; //Field offset: 0x0

	public static NavMeshLinkInstance AddLink(NavMeshLinkData link) { }

	[NativeName("AddLink")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static int AddLinkInternal(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	private static int AddLinkInternal_Injected(in NavMeshLinkData link, in Vector3 position, in Quaternion rotation) { }

	public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	[NativeName("LoadData")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static int AddNavMeshDataTransformedInternal(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	private static int AddNavMeshDataTransformedInternal_Injected(nint navMeshData, in Vector3 position, in Quaternion rotation) { }

	public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal_Injected(in Vector3 sourcePosition, in Vector3 targetPosition, int areaMask, nint path) { }

	[RequiredByNativeCode]
	private static void ClearPreUpdateListeners() { }

	[RequiredByNativeCode]
	private static void Internal_CallPreUpdateListeners() { }

	[StaticAccessor("GetNavMeshManager()")]
	internal static bool IsValidLinkHandle(int handle) { }

	[NativeName("IsValidSurfaceID")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static bool IsValidNavMeshDataHandle(int handle) { }

	[NativeName("RemoveLink")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static void RemoveLinkInternal(int handle) { }

	[NativeName("UnloadData")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static void RemoveNavMeshDataInternal(int handle) { }

	public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

	private static bool SamplePosition_Injected(in Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

}

