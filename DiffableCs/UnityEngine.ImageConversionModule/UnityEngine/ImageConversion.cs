namespace UnityEngine;

public static class ImageConversion
{

	public static NativeArray<byte> EncodeNativeArrayToEXR(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null, EXRFlags flags = null) { }

	public static NativeArray<byte> EncodeNativeArrayToJPG(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null, int quality = null) { }

	public static NativeArray<byte> EncodeNativeArrayToPNG(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	public static NativeArray<byte> EncodeNativeArrayToTGA(NativeArray<TSubsystem> input, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	private static void* UnsafeEncodeNativeArrayToEXR(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null, EXRFlags flags = null) { }

	private static void* UnsafeEncodeNativeArrayToJPG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null, int quality = null) { }

	private static void* UnsafeEncodeNativeArrayToPNG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

	private static void* UnsafeEncodeNativeArrayToTGA(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = null) { }

}

