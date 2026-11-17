namespace UnityEngine;

[NativeHeader("Runtime/SceneManager/SceneManager.h")]
[NativeHeader("Runtime/Export/Scripting/UnityEngineObject.bindings.h")]
[NativeHeader("Runtime/GameCode/CloneObject.h")]
[RequiredByNativeCode(GenerateProxy = False)]
public class Object
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnhandledExceptionEventHandler <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RegisterUECatcher>b__0_0(object sender, UnhandledExceptionEventArgs e) { }

	}

	internal static readonly int OffsetOfInstanceIDInCPlusPlusObject; //Field offset: 0x0
	private nint m_CachedPtr; //Field offset: 0x10

	public HideFlags hideFlags
	{
		 get { } //Length: 148
		 set { } //Length: 156
	}

	public string name
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static Object() { }

	public Object() { }

	private static void CheckNullArgument(object arg, string message) { }

	private static bool CompareBaseObjects(Object lhs, Object rhs) { }

	[ExcludeFromDocs]
	public static void Destroy(Object obj) { }

	[NativeMethod(Name = "Scripting::DestroyObjectFromScripting", IsFreeFunction = True, ThrowsException = True)]
	public static void Destroy(Object obj, float t) { }

	private static void Destroy_Injected(nint obj, float t) { }

	[ExcludeFromDocs]
	public static void DestroyImmediate(Object obj) { }

	[NativeMethod(Name = "Scripting::DestroyObjectFromScriptingImmediate", IsFreeFunction = True, ThrowsException = True)]
	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets) { }

	private static void DestroyImmediate_Injected(nint obj, bool allowDestroyingAssets) { }

	[NativeMethod(Name = "UnityEngineObjectBindings::DoesObjectWithInstanceIDExist", IsFreeFunction = True, IsThreadSafe = True)]
	internal static bool DoesObjectWithInstanceIDExist(EntityId instanceID) { }

	private static bool DoesObjectWithInstanceIDExist_Injected(in EntityId instanceID) { }

	[FreeFunction("GetSceneManager().DontDestroyOnLoad", ThrowsException = True)]
	public static void DontDestroyOnLoad(Object target) { }

	private static void DontDestroyOnLoad_Injected(nint target) { }

	public override bool Equals(object other) { }

	public static T FindAnyObjectByType(FindObjectsInactive findObjectsInactive) { }

	public static T FindAnyObjectByType() { }

	public static Object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	[Obsolete("FindFirstObjectByType has been deprecated because it relies on instance ID ordering. Use FindAnyObjectByType instead, which does not depend on ordering.", False)]
	public static T FindFirstObjectByType() { }

	[Obsolete("FindFirstObjectByType has been deprecated because it relies on instance ID ordering. Use FindAnyObjectByType instead, which does not depend on ordering.", False)]
	public static Object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectFromInstanceID")]
	[VisibleToOtherModules]
	internal static Object FindObjectFromInstanceID(EntityId instanceID) { }

	private static nint FindObjectFromInstanceID_Injected(in EntityId instanceID) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectFromInstanceIDThreadSafe", IsThreadSafe = True)]
	[VisibleToOtherModules]
	internal static Object FindObjectFromInstanceIDThreadSafe(EntityId instanceID) { }

	private static Object FindObjectFromInstanceIDThreadSafe_Injected(in EntityId instanceID) { }

	[Obsolete("Object.FindObjectOfType has been deprecated. Use Object.FindAnyObjectByType instead.", False)]
	public static T FindObjectOfType() { }

	[Obsolete("Object.FindObjectOfType has been deprecated. Use Object.FindAnyObjectByType instead.", False)]
	[TypeInferenceRule(0)]
	public static Object FindObjectOfType(Type type, bool includeInactive) { }

	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive) { }

	[Obsolete("FindObjectsByType with FindObjectsSortMode parameter has been deprecated. Use FindObjectsByType<T>() or FindObjectsByType<T>(FindObjectsInactive) instead. InstanceID will be replaced in the future with EntityId and previous sort order cannot be maintained.", False)]
	public static T[] FindObjectsByType(FindObjectsSortMode sortMode) { }

	[Obsolete("FindObjectsByType with FindObjectsSortMode parameter has been deprecated. Use FindObjectsByType<T>() or FindObjectsByType<T>(FindObjectsInactive) instead. InstanceID will be replaced in the future with EntityId and previous sort order cannot be maintained.", False)]
	public static T[] FindObjectsByType(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectsByType")]
	[Obsolete("FindObjectsByType with FindObjectsSortMode parameter has been deprecated. Use FindObjectsByType(Type) or FindObjectsByType(Type, FindObjectsInactive) instead. InstanceID will be replaced in the future with EntityId and previous sort order cannot be maintained.", False)]
	[TypeInferenceRule(2)]
	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	public static T[] FindObjectsByType(FindObjectsInactive findObjectsInactive) { }

	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	public static T[] FindObjectsOfType() { }

	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	public static T[] FindObjectsOfType(bool includeInactive) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfType")]
	[Obsolete("Object.FindObjectsOfType has been deprecated. Use Object.FindObjectsByType instead which lets you decide whether you need the results sorted or not.  FindObjectsOfType sorts the results by InstanceID but if you do not need this using FindObjectSortMode.None is considerably faster.", False)]
	[TypeInferenceRule(2)]
	public static Object[] FindObjectsOfType(Type type, bool includeInactive) { }

	[FreeFunction("UnityEngineObjectBindings::ForceLoadFromInstanceID")]
	[VisibleToOtherModules]
	internal static Object ForceLoadFromInstanceID(EntityId instanceID) { }

	private static nint ForceLoadFromInstanceID_Injected(in EntityId instanceID) { }

	public HideFlags get_hideFlags() { }

	private static HideFlags get_hideFlags_Injected(nint _unity_self) { }

	public string get_name() { }

	[RequiredByNativeCode]
	private nint GetCachedPtr() { }

	public EntityId GetEntityId() { }

	public override int GetHashCode() { }

	[Obsolete("GetInstanceID is deprecated. Use GetEntityId instead. This will be removed in a future version.", True)]
	public int GetInstanceID() { }

	[FreeFunction("UnityEngineObjectBindings::GetName", HasExplicitThis = True)]
	private string GetName() { }

	private static void GetName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	[NativeMethod(Name = "Object::GetOffsetOfInstanceIdMember", IsFreeFunction = True, IsThreadSafe = True)]
	private static int GetOffsetOfInstanceIDInCPlusPlusObject() { }

	[TypeInferenceRule(3)]
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation) { }

	[TypeInferenceRule(3)]
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent) { }

	[TypeInferenceRule(3)]
	public static Object Instantiate(Object original) { }

	public static T Instantiate(T original, Transform parent, bool worldPositionStays) { }

	[TypeInferenceRule(3)]
	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace) { }

	public static T Instantiate(T original, Transform parent) { }

	public static T Instantiate(T original, Vector3 position, Quaternion rotation, Transform parent) { }

	public static T Instantiate(T original, Vector3 position, Quaternion rotation) { }

	public static T Instantiate(T original) { }

	[NativeMethod(Name = "CloneObject", IsFreeFunction = True, ThrowsException = True)]
	private static Object Internal_CloneSingle(Object data) { }

	private static nint Internal_CloneSingle_Injected(nint data) { }

	[FreeFunction("CloneObject")]
	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays) { }

	private static nint Internal_CloneSingleWithParent_Injected(nint data, nint parent, bool worldPositionStays) { }

	[FreeFunction("InstantiateObject")]
	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot) { }

	private static nint Internal_InstantiateSingle_Injected(nint data, in Vector3 pos, in Quaternion rot) { }

	[FreeFunction("InstantiateObject")]
	private static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot) { }

	private static nint Internal_InstantiateSingleWithParent_Injected(nint data, nint parent, in Vector3 pos, in Quaternion rot) { }

	private static bool IsNativeObjectAlive(Object o) { }

	[FreeFunction("UnityEngineObjectBindings::IsPersistent")]
	internal static bool IsPersistent(Object obj) { }

	private static bool IsPersistent_Injected(nint obj) { }

	[FreeFunction("UnityEngineObjectBindings::MarkObjectDirty", HasExplicitThis = True)]
	internal void MarkDirty() { }

	private static void MarkDirty_Injected(nint _unity_self) { }

	public static bool op_Equality(Object x, Object y) { }

	public static bool op_Implicit(Object exists) { }

	public static bool op_Inequality(Object x, Object y) { }

	public void set_hideFlags(HideFlags value) { }

	private static void set_hideFlags_Injected(nint _unity_self, HideFlags value) { }

	public void set_name(string value) { }

	[RequiredByNativeCode]
	private void SetCachedPtr(nint ptr) { }

	[FreeFunction("UnityEngineObjectBindings::SetName", HasExplicitThis = True)]
	private void SetName(string name) { }

	private static void SetName_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	private static void ThrowArgumentExceptionForParentBeingDestroyed(string nameOfObjectToInstantiate, string parentName, string parameterName) { }

	[FreeFunction("UnityEngineObjectBindings::ToString")]
	private static string ToString(Object obj) { }

	public override string ToString() { }

	private static void ToString_Injected(nint obj, out ManagedSpanWrapper ret) { }

}

