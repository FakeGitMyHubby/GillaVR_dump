namespace UnityEngine.UIElements;

internal static class UIPainter2D
{

	public static void ClearSnapshots(nint handle) { }

	public static nint Create(bool computeBBox = null) { }

	public static void Destroy(nint handle) { }

	public static MeshWriteDataInterface ExecuteSnapshotFromJob(nint painterHandle, int i) { }

	private static void ExecuteSnapshotFromJob_Injected(nint painterHandle, int i, out MeshWriteDataInterface ret) { }

	public static void Reset(nint handle) { }

}

