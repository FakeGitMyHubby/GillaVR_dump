namespace UnityEngine.UIElements.StyleSheets;

internal class StyleSelectorHelper`1
{
	internal delegate GetCursorIdFunction
	{

		public GetCursorIdFunction(object object, nint method) { }

		public virtual int Invoke(StyleSheet sheet, StyleValueHandle handle) { }

	}


	private static void FastLookup(IDictionary<string, StyleComplexSelector> table, List<SelectorMatchRecord> matchedSelectors, StyleMatchingContext context, string input, ref SelectorMatchRecord record) { }

	public static void FindMatches(StyleMatchingContext context, List<SelectorMatchRecord> matchedSelectors, int parentSheetIndex) { }

	public static MatchResultInfo MatchesSelector(VisualElement element, StyleSelector selector) { }

	public static bool MatchRightToLeft(VisualElement element, StyleComplexSelector complexSelector, Action<VisualElement, MatchResultInfo> processResult) { }

	private static void TestSelectorLinkedList(StyleComplexSelector currentComplexSelector, List<SelectorMatchRecord> matchedSelectors, StyleMatchingContext context, ref SelectorMatchRecord record) { }

}

