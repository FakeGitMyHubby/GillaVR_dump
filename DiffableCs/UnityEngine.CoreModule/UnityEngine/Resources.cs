namespace UnityEngine;

[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
public sealed class Resources
{

	internal static T[] ConvertObjects(Object[] rawObjects) { }

	[FreeFunction("Resources_Bindings::DoesObjectWithInstanceIDExist", IsThreadSafe = True)]
	public static bool EntityIdIsValid(EntityId entityId) { }

	private static bool EntityIdIsValid_Injected(in EntityId entityId) { }

	[FreeFunction("Resources_Bindings::InstanceIDToObject")]
	public static Object EntityIdToObject(EntityId entityId) { }

	private static nint EntityIdToObject_Injected(in EntityId entityId) { }

	public static Object[] FindObjectsOfTypeAll(Type type) { }

	public static T[] FindObjectsOfTypeAll() { }

	[FreeFunction("GetScriptingBuiltinResource", ThrowsException = True)]
	[TypeInferenceRule(0)]
	public static Object GetBuiltinResource(Type type, string path) { }

	public static T GetBuiltinResource(string path) { }

	private static nint GetBuiltinResource_Injected(Type type, ref ManagedSpanWrapper path) { }

	public static Object Load(string path) { }

	public static T Load(string path) { }

	public static Object Load(string path, Type systemTypeInstance) { }

	public static T[] LoadAll(string path) { }

	public static Object[] LoadAll(string path, Type systemTypeInstance) { }

	public static ResourceRequest LoadAsync(string path) { }

	public static ResourceRequest LoadAsync(string path, Type type) { }

	public static void UnloadAsset(Object assetToUnload) { }

}

