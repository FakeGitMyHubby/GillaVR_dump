namespace UnityEngine.AI;

public static class NavMesh
{
	public static OnNavMeshPreUpdate onPreUpdate; //Field offset: 0x0

	public static NavMeshLinkInstance AddLink(NavMeshLinkData link) { }

	internal static int AddLinkInternal(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	private static int AddLinkInternal_Injected(in NavMeshLinkData link, in Vector3 position, in Quaternion rotation) { }

	public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	internal static int AddNavMeshDataTransformedInternal(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	private static int AddNavMeshDataTransformedInternal_Injected(nint navMeshData, in Vector3 position, in Quaternion rotation) { }

	public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal_Injected(in Vector3 sourcePosition, in Vector3 targetPosition, int areaMask, nint path) { }

	private static void ClearPreUpdateListeners() { }

	private static void Internal_CallPreUpdateListeners() { }

	internal static bool IsValidLinkHandle(int handle) { }

	internal static bool IsValidNavMeshDataHandle(int handle) { }

	internal static void RemoveLinkInternal(int handle) { }

	internal static void RemoveNavMeshDataInternal(int handle) { }

	public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

	private static bool SamplePosition_Injected(in Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

}

