namespace UnityEngine;

[NativeHeader("Runtime/Export/Camera/CullingGroup.bindings.h")]
public class CullingGroup : T
{
	public delegate CameraCallback
	{

		public CameraCallback(object object, nint method) { }

		public virtual void Invoke(Camera cam) { }

	}

	public delegate StateChanged
	{

		public StateChanged(object object, nint method) { }

		public virtual void Invoke(CullingGroupEvent sphere) { }

	}

	internal nint m_Ptr; //Field offset: 0x10
	private StateChanged m_OnStateChanged; //Field offset: 0x18

	public Camera targetCamera
	{
		 set { } //Length: 168
	}

	public CullingGroup() { }

	public void Dispose() { }

	[FreeFunction("CullingGroup_Bindings::Dispose", HasExplicitThis = True)]
	private void DisposeInternal() { }

	private static void DisposeInternal_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	[FreeFunction("CullingGroup_Bindings::FinalizerFailure", HasExplicitThis = True, IsThreadSafe = True)]
	private void FinalizerFailure() { }

	private static void FinalizerFailure_Injected(nint _unity_self) { }

	[FreeFunction("CullingGroup_Bindings::Init")]
	private static nint Init(object scripting) { }

	public int QueryIndices(bool visible, int[] result, int firstIndex) { }

	[FreeFunction("CullingGroup_Bindings::QueryIndices", HasExplicitThis = True, ThrowsException = True)]
	private int QueryIndices(bool visible, int distanceIndex, CullingQueryOptions options, int[] result, int firstIndex) { }

	private static int QueryIndices_Injected(nint _unity_self, bool visible, int distanceIndex, CullingQueryOptions options, ref ManagedSpanWrapper result, int firstIndex) { }

	[RequiredByNativeCode]
	private static void SendEvents(CullingGroup cullingGroup, nint eventsPtr, int count) { }

	public void set_targetCamera(Camera value) { }

	private static void set_targetCamera_Injected(nint _unity_self, nint value) { }

	[FreeFunction("CullingGroup_Bindings::SetBoundingDistances", HasExplicitThis = True)]
	public void SetBoundingDistances(float[] distances) { }

	private static void SetBoundingDistances_Injected(nint _unity_self, ref ManagedSpanWrapper distances) { }

	public void SetBoundingSphereCount(int count) { }

	private static void SetBoundingSphereCount_Injected(nint _unity_self, int count) { }

	public void SetBoundingSpheres(BoundingSphere[] array) { }

	private static void SetBoundingSpheres_Injected(nint _unity_self, BoundingSphere[] array) { }

	public void SetDistanceReferencePoint(Vector3 point) { }

	[FreeFunction("CullingGroup_Bindings::SetDistanceReferencePoint", HasExplicitThis = True)]
	private void SetDistanceReferencePoint_InternalVector3(Vector3 point) { }

	private static void SetDistanceReferencePoint_InternalVector3_Injected(nint _unity_self, in Vector3 point) { }

}

