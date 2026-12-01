namespace UnityEngine;

public class CullingGroup : JaggedSpan<RangeInt>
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

	private void DisposeInternal() { }

	private static void DisposeInternal_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	private void FinalizerFailure() { }

	private static void FinalizerFailure_Injected(nint _unity_self) { }

	private static nint Init(object scripting) { }

	public int QueryIndices(bool visible, int[] result, int firstIndex) { }

	private int QueryIndices(bool visible, int distanceIndex, CullingQueryOptions options, int[] result, int firstIndex) { }

	private static int QueryIndices_Injected(nint _unity_self, bool visible, int distanceIndex, CullingQueryOptions options, ref ManagedSpanWrapper result, int firstIndex) { }

	private static void SendEvents(CullingGroup cullingGroup, nint eventsPtr, int count) { }

	public void set_targetCamera(Camera value) { }

	private static void set_targetCamera_Injected(nint _unity_self, nint value) { }

	public void SetBoundingDistances(float[] distances) { }

	private static void SetBoundingDistances_Injected(nint _unity_self, ref ManagedSpanWrapper distances) { }

	public void SetBoundingSphereCount(int count) { }

	private static void SetBoundingSphereCount_Injected(nint _unity_self, int count) { }

	public void SetBoundingSpheres(BoundingSphere[] array) { }

	private static void SetBoundingSpheres_Injected(nint _unity_self, BoundingSphere[] array) { }

	public void SetDistanceReferencePoint(Vector3 point) { }

	private void SetDistanceReferencePoint_InternalVector3(Vector3 point) { }

	private static void SetDistanceReferencePoint_InternalVector3_Injected(nint _unity_self, in Vector3 point) { }

}

