namespace UnityEngine;

[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
[RequiredByNativeCode]
public class AssetBundleRequest : ResourceRequest
{

	public Object[] allAssets
	{
		[NativeMethod("GetAllLoadedAssets")]
		 get { } //Length: 80
	}

	public Object asset
	{
		 get { } //Length: 12
	}

	private AssetBundleRequest(nint ptr) { }

	[NativeMethod("GetAllLoadedAssets")]
	public Object[] get_allAssets() { }

	private static Object[] get_allAssets_Injected(nint _unity_self) { }

	public Object get_asset() { }

	[NativeMethod("GetLoadedAsset")]
	protected override Object GetResult() { }

	private static nint GetResult_Injected(nint _unity_self) { }

}

