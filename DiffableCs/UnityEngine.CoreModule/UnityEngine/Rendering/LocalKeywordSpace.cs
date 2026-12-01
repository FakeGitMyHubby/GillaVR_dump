namespace UnityEngine.Rendering;

public struct LocalKeywordSpace : T
{
	private readonly nint m_KeywordSpace; //Field offset: 0x0

	public uint keywordCount
	{
		 get { } //Length: 60
	}

	public override bool Equals(object o) { }

	public bool Equals(LocalKeywordSpace rhs) { }

	public uint get_keywordCount() { }

	public override int GetHashCode() { }

	private uint GetKeywordCount() { }

	public static bool op_Equality(LocalKeywordSpace lhs, LocalKeywordSpace rhs) { }

}

