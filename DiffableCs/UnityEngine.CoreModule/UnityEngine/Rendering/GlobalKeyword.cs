namespace UnityEngine.Rendering;

public struct GlobalKeyword
{
	internal readonly uint m_Index; //Field offset: 0x0

	public string name
	{
		 get { } //Length: 8
	}

	public GlobalKeyword(string name) { }

	public static GlobalKeyword Create(string name) { }

	private static void CreateGlobalKeyword(string keyword) { }

	private static void CreateGlobalKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	public string get_name() { }

	private static uint GetGlobalKeywordCount() { }

	private static uint GetGlobalKeywordIndex(string keyword) { }

	private static uint GetGlobalKeywordIndex_Injected(ref ManagedSpanWrapper keyword) { }

	private static string GetGlobalKeywordName(uint keywordIndex) { }

	private static void GetGlobalKeywordName_Injected(uint keywordIndex, out ManagedSpanWrapper ret) { }

	public override string ToString() { }

}

