namespace Unity.U2D.Physics;

[IsReadOnly]
internal struct PhysicsTransformWatcher
{
	private static Dictionary<Transform, HashSet<ITransformChangedCallback>> s_TransformWatchers; //Field offset: 0x0

	public static void SendCallbacks(ref NativeArray<TransformChangeEvent> transformChangeEvents) { }

	[RequiredByNativeCode]
	private static void TransformChangedCallback(PhysicsBuffer physicsBuffer) { }

	[RequiredByNativeCode]
	private static void TransformParentHierarchyChangedCallback(PhysicsBuffer physicsBuffer) { }

}

