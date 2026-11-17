namespace Fusion;

[Extension]
internal static class SpanExtensions
{

	[Extension]
	internal static void RepeatingCopyTo(ReadOnlySpan<byte> src, Span<byte> dst) { }

	[Extension]
	internal static bool RepeatingSequenceEqualTo(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other) { }

}

