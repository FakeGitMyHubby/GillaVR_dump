namespace UnityEngine.AI;

[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMeshPath.bindings.h")]
public sealed class NavMeshPath
{
	public delegate OnNavMeshPreUpdate
	{

		public OnNavMeshPreUpdate(object object, nint method) { }

		public virtual void Invoke() { }

	}

	internal nint m_Ptr; //Field offset: 0x10
	internal Vector3[] m_Corners; //Field offset: 0x18

	public Vector3[] corners
	{
		 get { } //Length: 24
	}

	public NavMeshPathStatus status
	{
		 get { } //Length: 80
	}

	public NavMeshPath() { }

	private void CalculateCorners() { }

	[FreeFunction("NavMeshPathScriptBindings::CalculateCornersInternal", HasExplicitThis = True)]
	private Vector3[] CalculateCornersInternal() { }

	private static void CalculateCornersInternal_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	public void ClearCorners() { }

	[FreeFunction("NavMeshPathScriptBindings::ClearCornersInternal", HasExplicitThis = True)]
	private void ClearCornersInternal() { }

	private static void ClearCornersInternal_Injected(nint _unity_self) { }

	[FreeFunction("NavMeshPathScriptBindings::DestroyNavMeshPath", IsThreadSafe = True)]
	private static void DestroyNavMeshPath(nint ptr) { }

	protected override void Finalize() { }

	public Vector3[] get_corners() { }

	public NavMeshPathStatus get_status() { }

	private static NavMeshPathStatus get_status_Injected(nint _unity_self) { }

	[FreeFunction("NavMeshPathScriptBindings::InitializeNavMeshPath")]
	private static nint InitializeNavMeshPath() { }

}

