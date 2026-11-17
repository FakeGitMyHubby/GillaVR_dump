namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Transform/NativeTransformUtils.h")]
internal static class NativeTransformUtils
{
	private delegate ContainsPointDelegate
	{

		public ContainsPointDelegate(object object, nint method) { }

		public virtual bool Invoke(UnmanagedDataHandle handle, float x, float y) { }

	}


	private static NativeTransformUtils() { }

	public static void InitSharedManager(nint managerPtr) { }

	public static UnmanagedDataHandle PerformPick(UnmanagedDataHandle root, Vector3 localPoint, bool includeIgnoredElement, UnmanagedHandleBuffer* results) { }

	private static void PerformPick_Injected(in UnmanagedDataHandle root, in Vector3 localPoint, bool includeIgnoredElement, UnmanagedHandleBuffer* results, out UnmanagedDataHandle ret) { }

	public static void UpdateBoundingBox(UnmanagedDataHandle handle) { }

	private static void UpdateBoundingBox_Injected(in UnmanagedDataHandle handle) { }

	public static void UpdateWorldTransform(UnmanagedDataHandle handle) { }

	private static void UpdateWorldTransform_Injected(in UnmanagedDataHandle handle) { }

}

