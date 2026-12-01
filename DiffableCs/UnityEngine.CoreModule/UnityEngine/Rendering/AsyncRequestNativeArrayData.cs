namespace UnityEngine.Rendering;

internal struct AsyncRequestNativeArrayData
{
	public void* nativeArrayBuffer; //Field offset: 0x0
	public long lengthInBytes; //Field offset: 0x8

	public static AsyncRequestNativeArrayData CreateAndCheckAccess(NativeArray<T> array) { }

}

