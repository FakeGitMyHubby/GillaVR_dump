namespace Unity.Collections.LowLevel.Unsafe;

public static class NativeReferenceUnsafeUtility
{

	public static T* GetUnsafePtr(NativeReference<T> reference) { }

	public static T* GetUnsafePtrWithoutChecks(NativeReference<T> reference) { }

	public static T* GetUnsafeReadOnlyPtr(NativeReference<T> reference) { }

}

