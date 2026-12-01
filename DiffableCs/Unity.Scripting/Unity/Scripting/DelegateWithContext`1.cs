namespace Unity.Scripting;

internal sealed class DelegateWithContext`1
{
	private readonly nint <NativeInvocationContext>k__BackingField; //Field offset: 0x0
	private readonly T <NativeDelegate>k__BackingField; //Field offset: 0x0
	private readonly ProfilerMarker <ProfilerMarker>k__BackingField; //Field offset: 0x0

	public T NativeDelegate
	{
		 get { } //Length: 8
	}

	public nint NativeInvocationContext
	{
		 get { } //Length: 8
	}

	public ProfilerMarker ProfilerMarker
	{
		 get { } //Length: 8
	}

	public DelegateWithContext`1(nint nativeInvocationContext, T nativeDelegate, string subsystemIdentifier) { }

	public override bool Equals(object obj) { }

	private bool Equals(DelegateWithContext<T> other) { }

	public T get_NativeDelegate() { }

	public nint get_NativeInvocationContext() { }

	public ProfilerMarker get_ProfilerMarker() { }

	public override int GetHashCode() { }

}

