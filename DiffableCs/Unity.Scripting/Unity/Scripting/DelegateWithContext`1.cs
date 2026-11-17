namespace Unity.Scripting;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DelegateWithContext`1
{
	[CompilerGenerated]
	private readonly nint <NativeInvocationContext>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <NativeDelegate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ProfilerMarker <ProfilerMarker>k__BackingField; //Field offset: 0x0

	public T NativeDelegate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public nint NativeInvocationContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ProfilerMarker ProfilerMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DelegateWithContext`1(nint nativeInvocationContext, T nativeDelegate, string subsystemIdentifier) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	private bool Equals(DelegateWithContext<T> other) { }

	[CompilerGenerated]
	public T get_NativeDelegate() { }

	[CompilerGenerated]
	public nint get_NativeInvocationContext() { }

	[CompilerGenerated]
	public ProfilerMarker get_ProfilerMarker() { }

	public override int GetHashCode() { }

}

