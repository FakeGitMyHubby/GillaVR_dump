namespace Unity.Collections;

[AttributeUsage(256)]
[RequiredByNativeCode]
public sealed class DeallocateOnJobCompletionAttribute : Attribute
{

	public DeallocateOnJobCompletionAttribute() { }

}

