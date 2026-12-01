namespace UnityEngine;

public class AssetBundle : Object
{

	private AssetBundle() { }

	internal static T[] ConvertObjects(Object[] rawObjects) { }

	public string[] GetAllAssetNames() { }

	private static string[] GetAllAssetNames_Injected(nint _unity_self) { }

	public static IEnumerable<AssetBundle> GetAllLoadedAssetBundles() { }

	internal static AssetBundle[] GetAllLoadedAssetBundles_Native() { }

	public TDescriptor LoadAsset(string name) { }

	public Object LoadAsset(string name, Type type) { }

	private Object LoadAsset_Internal(string name, Type type) { }

	private static nint LoadAsset_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public AssetBundleRequest LoadAssetAsync(string name) { }

	public AssetBundleRequest LoadAssetAsync(string name, Type type) { }

	private AssetBundleRequest LoadAssetAsync_Internal(string name, Type type) { }

	private static nint LoadAssetAsync_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public Object[] LoadAssetWithSubAssets(string name, Type type) { }

	public T[] LoadAssetWithSubAssets(string name) { }

	internal Object[] LoadAssetWithSubAssets_Internal(string name, Type type) { }

	private static Object[] LoadAssetWithSubAssets_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name) { }

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name, Type type) { }

	private AssetBundleRequest LoadAssetWithSubAssetsAsync_Internal(string name, Type type) { }

	private static nint LoadAssetWithSubAssetsAsync_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper name, Type type) { }

	public static AssetBundle LoadFromFile(string path) { }

	internal static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset) { }

	private static nint LoadFromFile_Internal_Injected(ref ManagedSpanWrapper path, uint crc, ulong offset) { }

	public static AssetBundle LoadFromStream(Stream stream) { }

	public static AssetBundleCreateRequest LoadFromStreamAsync(Stream stream) { }

	internal static AssetBundleCreateRequest LoadFromStreamAsyncInternal(Stream stream, uint crc, uint managedReadBufferSize) { }

	private static nint LoadFromStreamAsyncInternal_Injected(Stream stream, uint crc, uint managedReadBufferSize) { }

	internal static AssetBundle LoadFromStreamInternal(Stream stream, uint crc, uint managedReadBufferSize) { }

	private static nint LoadFromStreamInternal_Injected(Stream stream, uint crc, uint managedReadBufferSize) { }

	internal static void ValidateLoadFromStream(Stream stream) { }

}

