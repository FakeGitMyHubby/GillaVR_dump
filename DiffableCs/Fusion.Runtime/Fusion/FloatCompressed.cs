namespace Fusion;

[NetworkStructWeaved(1)]
public struct FloatCompressed : Action<ListCertificateSummariesResponse>, T
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_VALUE_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_VALUE_ENCODED = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int valueEncoded; //Field offset: 0x0

	[IsReadOnly]
	public bool Equals(FloatCompressed other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(FloatCompressed left, FloatCompressed right) { }

	public static FloatCompressed op_Implicit(float v) { }

	public static float op_Implicit(FloatCompressed q) { }

	public static bool op_Inequality(FloatCompressed left, FloatCompressed right) { }

}

