namespace UnityEngine.Rendering;

[Extension]
internal static class JaggedSpanExtensions
{

	[Extension]
	public static bool HasDuplicates(JaggedSpan<EntityId> jaggedSpan) { }

	[Extension]
	public static JaggedSpan<T> ToJaggedSpan(NativeArray<T> array, Allocator allocator) { }

}

