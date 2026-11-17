namespace UnityEngine;

[NativeHeader("Runtime/Misc/ObjectDispatcher.h")]
[RequiredByNativeCode]
[StaticAccessor("GetObjectDispatcher()", 0)]
internal sealed class ObjectDispatcher : T
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(Gradient graident) { }

	}

	public enum TransformTrackingType : int
	{
		GlobalTRS = null,
		LocalTRS = null,
		Hierarchy = null,
	}

	[Flags]
	public enum TypeTrackingFlags : int
	{
		SceneObjects = null,
		Assets = null,
		EditorOnlyObjects = null,
		Default = null,
		All = null,
	}

	private static Action<Object[], nint, nint, int, int, Action<TypeDispatchData>> s_TypeDispatch; //Field offset: 0x0
	private static Action<nint, nint, nint, nint, nint, nint, int, Action<TransformDispatchData>> s_TransformDispatch; //Field offset: 0x8
	private nint m_Ptr; //Field offset: 0x10
	private Allocator m_DispatchAllocator; //Field offset: 0x18
	private TypeDispatchData m_TypeDispatchData; //Field offset: 0x20
	private TransformDispatchData m_TransformDispatchData; //Field offset: 0x48
	private Component[] m_TransformedComponents; //Field offset: 0xA8
	private Action<TypeDispatchData> m_TypeDataCallback; //Field offset: 0xB0
	private Action<TransformDispatchData> m_TransformDataCallback; //Field offset: 0xB8
	private Action<Component[]> m_TransformComponentCallback; //Field offset: 0xC0

	public bool valid
	{
		 get { } //Length: 16
	}

	private static ObjectDispatcher() { }

	public ObjectDispatcher() { }

	private static nint CreateDispatchSystemHandle() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void DestroyDispatchSystemHandle(nint ptr) { }

	private void DispatchCallback(Component[] components) { }

	private void DispatchCallback(TypeDispatchData data) { }

	private void DispatchCallback(TransformDispatchData data) { }

	public void DispatchTransformChangesAndClear(Type type, TransformTrackingType trackingType, Action<TransformDispatchData> callback) { }

	private static void DispatchTransformDataChangesAndClear(nint ptr, Type type, TransformTrackingType trackingType, Action<nint, nint, nint, nint, nint, nint, int, Action<TransformDispatchData>> callback, Action<TransformDispatchData> param) { }

	private static void DispatchTypeChangesAndClear(nint ptr, Type type, Action<Object[], nint, nint, int, int, Action<TypeDispatchData>> callback, bool sortByInstanceID, bool noScriptingArray, Action<TypeDispatchData> param) { }

	public void DispatchTypeChangesAndClear(Type type, Action<TypeDispatchData> callback, bool sortByInstanceID = null, bool noScriptingArray = null) { }

	private void Dispose(bool disposing) { }

	public void Dispose() { }

	public void EnableTransformTracking(TransformTrackingType trackingType) { }

	public void EnableTransformTracking(TransformTrackingType trackingType, Type[] types) { }

	private static void EnableTransformTracking(nint ptr, Type type, TransformTrackingType trackingType) { }

	private static void EnableTypeTracking(nint ptr, Type type, TypeTrackingFlags typeTrackingMask) { }

	public void EnableTypeTracking(TypeTrackingFlags typeTrackingMask, Type[] types) { }

	public void EnableTypeTracking(TypeTrackingFlags typeTrackingMask = null) { }

	protected override void Finalize() { }

	public bool get_valid() { }

	public TransformDispatchData GetTransformChangesAndClear(Type type, TransformTrackingType trackingType, Allocator allocator) { }

	public TransformDispatchData GetTransformChangesAndClear(TransformTrackingType trackingType, Allocator allocator) { }

	public TypeDispatchData GetTypeChangesAndClear(Allocator allocator, bool sortByInstanceID = null, bool noScriptingArray = null) { }

	public TypeDispatchData GetTypeChangesAndClear(Type type, Allocator allocator, bool sortByInstanceID = null, bool noScriptingArray = null) { }

	private void ValidateComponentTypeAndThrow(Type type) { }

	private void ValidateSystemHandleAndThrow() { }

	private void ValidateTypeAndThrow(Type type) { }

}

