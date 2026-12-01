namespace UnityEngine.TextCore.Text;

internal class TextSelectionService
{

	internal static float GetCharacterHeightFromIndex(nint textGenerationInfo, int index) { }

	internal static int GetCursorLogicalIndexFromPosition(nint textGenerationInfo, Vector2 position) { }

	private static int GetCursorLogicalIndexFromPosition_Injected(nint textGenerationInfo, in Vector2 position) { }

	internal static Vector2 GetCursorPositionFromLogicalIndex(nint textGenerationInfo, int logicalIndex) { }

	private static void GetCursorPositionFromLogicalIndex_Injected(nint textGenerationInfo, int logicalIndex, out Vector2 ret) { }

	internal static int GetEndOfPreviousWord(nint textGenerationInfo, int currentIndex) { }

	internal static int GetFirstCharacterIndexOnLine(nint textGenerationInfo, int currentIndex) { }

	internal static Rect[] GetHighlightRectangles(nint textGenerationInfo, int cursorIndex, int selectIndex) { }

	private static void GetHighlightRectangles_Injected(nint textGenerationInfo, int cursorIndex, int selectIndex, out BlittableArrayWrapper ret) { }

	internal static int GetLastCharacterIndexOnLine(nint textGenerationInfo, int currentIndex) { }

	internal static float GetLineHeight(nint textGenerationInfo, int lineIndex) { }

	internal static int GetLineNumber(nint textGenerationInfo, int logicalIndex) { }

	internal static int GetStartOfNextWord(nint textGenerationInfo, int currentIndex) { }

	internal static int GetValidPointIndex(nint textGenerationInfo, int index) { }

	internal static int LineDownCharacterPosition(nint textGenerationInfo, int originalPos) { }

	internal static int LineUpCharacterPosition(nint textGenerationInfo, int originalPos) { }

	internal static int NextCodePointIndex(nint textGenerationInfo, int currentIndex) { }

	internal static int PreviousCodePointIndex(nint textGenerationInfo, int currentIndex) { }

	internal static void SelectCurrentParagraph(nint textGenerationInfo, ref int cursorIndex, ref int selectIndex) { }

	internal static void SelectCurrentWord(nint textGenerationInfo, int currentIndex, ref int startIndex, ref int endIndex) { }

	internal static void SelectToEndOfParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	internal static void SelectToNextParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	internal static void SelectToPreviousParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	internal static void SelectToStartOfParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	internal static string Substring(nint textGenerationInfo, int startIndex, int endIndex) { }

	private static void Substring_Injected(nint textGenerationInfo, int startIndex, int endIndex, out ManagedSpanWrapper ret) { }

}

