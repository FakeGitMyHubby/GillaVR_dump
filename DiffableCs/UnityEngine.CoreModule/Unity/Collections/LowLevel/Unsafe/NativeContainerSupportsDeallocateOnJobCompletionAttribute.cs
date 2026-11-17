namespace Unity.Collections.LowLevel.Unsafe;

[AttributeUsage(8)]
[RequiredByNativeCode]
public sealed class NativeContainerSupportsDeallocateOnJobCompletionAttribute : Attribute
{

	public NativeContainerSupportsDeallocateOnJobCompletionAttribute() { }

}

