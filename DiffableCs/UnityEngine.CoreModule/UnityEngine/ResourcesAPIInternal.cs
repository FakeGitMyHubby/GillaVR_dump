namespace UnityEngine;

internal static class ResourcesAPIInternal
{

	public static Object[] FindObjectsOfTypeAll(Type type) { }

	public static Shader FindShaderByName(string name) { }

	private static nint FindShaderByName_Injected(ref ManagedSpanWrapper name) { }

	public static Object Load(string path, Type systemTypeInstance) { }

	private static nint Load_Injected(ref ManagedSpanWrapper path, Type systemTypeInstance) { }

	public static Object[] LoadAll(string path, Type systemTypeInstance) { }

	private static Object[] LoadAll_Injected(ref ManagedSpanWrapper path, Type systemTypeInstance) { }

	internal static ResourceRequest LoadAsyncInternal(string path, Type type) { }

	private static nint LoadAsyncInternal_Injected(ref ManagedSpanWrapper path, Type type) { }

	public static void UnloadAsset(Object assetToUnload) { }

	private static void UnloadAsset_Injected(nint assetToUnload) { }

}

