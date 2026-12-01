namespace UnityEngine;

public class AssetBundleRequest : ResourceRequest
{
	internal static class BindingsMarshaller
	{

		public static AssetBundleCreateRequest ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(AssetBundleCreateRequest assetBundleCreateRequest) { }

	}


	public Object[] allAssets
	{
		 get { } //Length: 80
	}

	public Object asset
	{
		 get { } //Length: 12
	}

	private AssetBundleRequest(nint ptr) { }

	public Object[] get_allAssets() { }

	private static Object[] get_allAssets_Injected(nint _unity_self) { }

	public Object get_asset() { }

	protected override Object GetResult() { }

	private static nint GetResult_Injected(nint _unity_self) { }

}

