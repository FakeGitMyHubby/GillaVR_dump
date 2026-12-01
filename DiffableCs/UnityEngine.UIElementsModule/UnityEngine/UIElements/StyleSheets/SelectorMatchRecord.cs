namespace UnityEngine.UIElements.StyleSheets;

internal struct SelectorMatchRecord : IEnumerator<InternedString>
{
	public StyleSheet sheet; //Field offset: 0x0
	public int styleSheetIndexInStack; //Field offset: 0x8
	public StyleComplexSelector complexSelector; //Field offset: 0x10

	public SelectorMatchRecord(StyleSheet sheet, int styleSheetIndexInStack) { }

	public static int Compare(SelectorMatchRecord a, SelectorMatchRecord b) { }

	public bool Equals(SelectorMatchRecord other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}

