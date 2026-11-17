namespace UnityEngine;

[Extension]
[NativeHeader("Modules/ImageConversion/ScriptBindings/ImageConversion.bindings.h")]
public static class ImageConversion
{

	public static NativeArray<byte> EncodeNativeArrayToEXR(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null, EXRFlags flags = null) { }

	public static NativeArray<byte> EncodeNativeArrayToJPG(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null, int quality = null) { }

	public static NativeArray<byte> EncodeNativeArrayToPNG(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	public static NativeArray<byte> EncodeNativeArrayToTGA(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	[FreeFunction("ImageConversionBindings::UnsafeEncodeNativeArrayToEXR", True)]
	private static void* UnsafeEncodeNativeArrayToEXR(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null, EXRFlags flags = null) { }

	[FreeFunction("ImageConversionBindings::UnsafeEncodeNativeArrayToJPG", True)]
	private static void* UnsafeEncodeNativeArrayToJPG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null, int quality = null) { }

	[FreeFunction("ImageConversionBindings::UnsafeEncodeNativeArrayToPNG", True)]
	private static void* UnsafeEncodeNativeArrayToPNG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	[FreeFunction("ImageConversionBindings::UnsafeEncodeNativeArrayToTGA", True)]
	private static void* UnsafeEncodeNativeArrayToTGA(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

}

