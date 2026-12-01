namespace UnityEngine;

public static class CustomRenderTextureManager
{
	private static Action<CustomRenderTexture> textureLoaded; //Field offset: 0x0
	private static Action<CustomRenderTexture> textureUnloaded; //Field offset: 0x8

	private static void InvokeOnTextureLoaded_Internal(CustomRenderTexture source) { }

	private static void InvokeOnTextureUnloaded_Internal(CustomRenderTexture source) { }

}

