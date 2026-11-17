namespace UnityEngine.InputSystem.Utilities;

internal struct PredictiveParser
{
	private int m_Position; //Field offset: 0x0

	public void AcceptInt(ReadOnlySpan<char> str) { }

	public bool AcceptSingleChar(ReadOnlySpan<char> str, char c) { }

	public bool AcceptString(ReadOnlySpan<char> input, out ReadOnlySpan<char> output) { }

	public int ExpectInt(ReadOnlySpan<char> str) { }

	public void ExpectSingleChar(ReadOnlySpan<char> str, char c) { }

	public ReadOnlySpan<char> ExpectString(ReadOnlySpan<char> str) { }

}

