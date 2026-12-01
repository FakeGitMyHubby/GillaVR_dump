namespace Unity.U2D.Physics;

internal struct PhysicsTransformWatcher
{
	private static Dictionary<Transform, HashSet<ITransformChangedCallback>> s_TransformWatchers; //Field offset: 0x0

	public static void SendCallbacks(ref NativeArray<TransformChangeEvent> transformChangeEvents) { }

	private static void TransformChangedCallback(PhysicsBuffer physicsBuffer) { }

	private static void TransformParentHierarchyChangedCallback(PhysicsBuffer physicsBuffer) { }

}

