namespace UnityEngine;

public class Object
{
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

	public static void Destroy(Object obj) { }

	public static void Destroy(Object obj, float t) { }

	private static void Destroy_Injected(nint obj, float t) { }

	public static void DestroyImmediate(Object obj) { }

	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets) { }

	private static void DestroyImmediate_Injected(nint obj, bool allowDestroyingAssets) { }

	internal static bool DoesObjectWithInstanceIDExist(EntityId instanceID) { }

	private static bool DoesObjectWithInstanceIDExist_Injected(in EntityId instanceID) { }

	public static void DontDestroyOnLoad(Object target) { }

	private static void DontDestroyOnLoad_Injected(nint target) { }

	public override bool Equals(object other) { }

	public static T FindAnyObjectByType(FindObjectsInactive findObjectsInactive) { }

	public static T FindAnyObjectByType() { }

	public static Object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	public static T FindFirstObjectByType() { }

	public static Object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	internal static Object FindObjectFromInstanceID(EntityId instanceID) { }

	private static nint FindObjectFromInstanceID_Injected(in EntityId instanceID) { }

	internal static Object FindObjectFromInstanceIDThreadSafe(EntityId instanceID) { }

	private static Object FindObjectFromInstanceIDThreadSafe_Injected(in EntityId instanceID) { }

	public static T FindObjectOfType() { }

	public static Object FindObjectOfType(Type type, bool includeInactive) { }

	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive) { }

	public static T[] FindObjectsByType(FindObjectsSortMode sortMode) { }

	public static T[] FindObjectsByType(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	public static T[] FindObjectsByType(FindObjectsInactive findObjectsInactive) { }

	public static T[] FindObjectsOfType() { }

	public static T[] FindObjectsOfType(bool includeInactive) { }

	public static Object[] FindObjectsOfType(Type type, bool includeInactive) { }

	internal static Object ForceLoadFromInstanceID(EntityId instanceID) { }

	private static nint ForceLoadFromInstanceID_Injected(in EntityId instanceID) { }

	public HideFlags get_hideFlags() { }

	private static HideFlags get_hideFlags_Injected(nint _unity_self) { }

	public string get_name() { }

	private nint GetCachedPtr() { }

	public EntityId GetEntityId() { }

	public override int GetHashCode() { }

	public int GetInstanceID() { }

	private string GetName() { }

	private static void GetName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	private static int GetOffsetOfInstanceIDInCPlusPlusObject() { }

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation) { }

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent) { }

	public static Object Instantiate(Object original) { }

	public static T Instantiate(T original, Transform parent, bool worldPositionStays) { }

	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace) { }

	public static T Instantiate(T original, Transform parent) { }

	public static T Instantiate(T original, Vector3 position, Quaternion rotation, Transform parent) { }

	public static T Instantiate(T original, Vector3 position, Quaternion rotation) { }

	public static T Instantiate(T original) { }

	private static Object Internal_CloneSingle(Object data) { }

	private static nint Internal_CloneSingle_Injected(nint data) { }

	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays) { }

	private static nint Internal_CloneSingleWithParent_Injected(nint data, nint parent, bool worldPositionStays) { }

	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot) { }

	private static nint Internal_InstantiateSingle_Injected(nint data, in Vector3 pos, in Quaternion rot) { }

	private static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot) { }

	private static nint Internal_InstantiateSingleWithParent_Injected(nint data, nint parent, in Vector3 pos, in Quaternion rot) { }

	private static bool IsNativeObjectAlive(Object o) { }

	internal static bool IsPersistent(Object obj) { }

	private static bool IsPersistent_Injected(nint obj) { }

	internal void MarkDirty() { }

	private static void MarkDirty_Injected(nint _unity_self) { }

	public static bool op_Equality(Object x, Object y) { }

	public static bool op_Implicit(Object exists) { }

	public static bool op_Inequality(Object x, Object y) { }

	public void set_hideFlags(HideFlags value) { }

	private static void set_hideFlags_Injected(nint _unity_self, HideFlags value) { }

	public void set_name(string value) { }

	private void SetCachedPtr(nint ptr) { }

	private void SetName(string name) { }

	private static void SetName_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	private static void ThrowArgumentExceptionForParentBeingDestroyed(string nameOfObjectToInstantiate, string parentName, string parameterName) { }

	private static string ToString(Object obj) { }

	public override string ToString() { }

	private static void ToString_Injected(nint obj, out ManagedSpanWrapper ret) { }

}

