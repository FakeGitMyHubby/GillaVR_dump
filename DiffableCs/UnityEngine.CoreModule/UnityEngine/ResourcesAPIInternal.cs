namespace UnityEngine;

[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
internal static class ResourcesAPIInternal
{

	[FreeFunction("Resources_Bindings::FindObjectsOfTypeAll")]
	[TypeInferenceRule(2)]
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	[FreeFunction("GetShaderNameRegistry().FindShader")]
	public static Shader FindShaderByName(string name) { }

	private static nint FindShaderByName_Injected(ref ManagedSpanWrapper name) { }

	[FreeFunction("Resources_Bindings::Load", ThrowsException = True)]
	[TypeInferenceRule(1)]
	public static Object Load(string path, Type systemTypeInstance) { }

	private static nint Load_Injected(ref ManagedSpanWrapper path, Type systemTypeInstance) { }

	[FreeFunction("Resources_Bindings::LoadAll", ThrowsException = True)]
	public static Object[] LoadAll(string path, Type systemTypeInstance) { }

	private static Object[] LoadAll_Injected(ref ManagedSpanWrapper path, Type systemTypeInstance) { }

	[FreeFunction("Resources_Bindings::LoadAsyncInternal")]
	internal static ResourceRequest LoadAsyncInternal(string path, Type type) { }

	private static nint LoadAsyncInternal_Injected(ref ManagedSpanWrapper path, Type type) { }

	[FreeFunction("Scripting::UnloadAssetFromScripting")]
	public static void UnloadAsset(Object assetToUnload) { }

	private static void UnloadAsset_Injected(nint assetToUnload) { }

}

