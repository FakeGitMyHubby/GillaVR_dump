namespace UnityEngine;

public sealed class Resources
{

	internal static T[] ConvertObjects(Object[] rawObjects) { }

	public static bool EntityIdIsValid(EntityId entityId) { }

	private static bool EntityIdIsValid_Injected(in EntityId entityId) { }

	public static Object EntityIdToObject(EntityId entityId) { }

	private static nint EntityIdToObject_Injected(in EntityId entityId) { }

	public static Object[] FindObjectsOfTypeAll(Type type) { }

	public static T[] FindObjectsOfTypeAll() { }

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

