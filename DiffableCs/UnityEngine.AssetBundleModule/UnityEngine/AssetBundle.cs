namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Scripting/ScriptingUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleSaveAndLoadHelper.h")]
[NativeHeader("AssetBundleScriptingClasses.h")]
[NativeHeader("Runtime/Scripting/ScriptingExportUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromManagedStreamAsyncOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromMemoryAsyncOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromFileAsyncOperation.h")]
public class AssetBundle : Object
{

	private AssetBundle() { }

	internal static T[] ConvertObjects(Object[] rawObjects) { }

	public static IEnumerable<AssetBundle> GetAllLoadedAssetBundles() { }

	[FreeFunction("GetAllAssetBundles")]
	internal static AssetBundle[] GetAllLoadedAssetBundles_Native() { }

	public T LoadAsset(string name) { }

	[TypeInferenceRule(1)]
	public Object LoadAsset(string name, Type type) { }

	[NativeMethod("LoadAsset_Internal", ThrowsException = True)]
	[TypeInferenceRule(1)]
	private Object LoadAsset_Internal(string name, Type type) { }

	private static nint LoadAsset_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public AssetBundleRequest LoadAssetAsync(string name) { }

	public AssetBundleRequest LoadAssetAsync(string name, Type type) { }

	[NativeMethod("LoadAssetAsync_Internal", ThrowsException = True)]
	private AssetBundleRequest LoadAssetAsync_Internal(string name, Type type) { }

	private static nint LoadAssetAsync_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public T[] LoadAssetWithSubAssets(string name) { }

	public Object[] LoadAssetWithSubAssets(string name, Type type) { }

	[NativeMethod("LoadAssetWithSubAssets_Internal", ThrowsException = True)]
	internal Object[] LoadAssetWithSubAssets_Internal(string name, Type type) { }

	private static Object[] LoadAssetWithSubAssets_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name) { }

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name, Type type) { }

	[NativeMethod("LoadAssetWithSubAssetsAsync_Internal", ThrowsException = True)]
	private AssetBundleRequest LoadAssetWithSubAssetsAsync_Internal(string name, Type type) { }

	private static nint LoadAssetWithSubAssetsAsync_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public static AssetBundle LoadFromFile(string path) { }

	[FreeFunction("LoadFromFile")]
	internal static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset) { }

	private static nint LoadFromFile_Internal_Injected(ref ManagedSpanWrapper path, uint crc, ulong offset) { }

}

