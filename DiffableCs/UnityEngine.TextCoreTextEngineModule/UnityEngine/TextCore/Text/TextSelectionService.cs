namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextSelectionService.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements.PlayModeTests"})]
internal class TextSelectionService
{

	[NativeMethod(Name = "TextSelectionService::GetCharacterHeightFromIndex")]
	internal static float GetCharacterHeightFromIndex(nint textGenerationInfo, int index) { }

	[NativeMethod(Name = "TextSelectionService::GetCursorLogicalIndexFromPosition")]
	internal static int GetCursorLogicalIndexFromPosition(nint textGenerationInfo, Vector2 position) { }

	private static int GetCursorLogicalIndexFromPosition_Injected(nint textGenerationInfo, in Vector2 position) { }

	[NativeMethod(Name = "TextSelectionService::GetCursorPositionFromLogicalIndex")]
	internal static Vector2 GetCursorPositionFromLogicalIndex(nint textGenerationInfo, int logicalIndex) { }

	private static void GetCursorPositionFromLogicalIndex_Injected(nint textGenerationInfo, int logicalIndex, out Vector2 ret) { }

	[NativeMethod(Name = "TextSelectionService::GetEndOfPreviousWord")]
	internal static int GetEndOfPreviousWord(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetFirstCharacterIndexOnLine")]
	internal static int GetFirstCharacterIndexOnLine(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetHighlightRectangles")]
	internal static Rect[] GetHighlightRectangles(nint textGenerationInfo, int cursorIndex, int selectIndex) { }

	private static void GetHighlightRectangles_Injected(nint textGenerationInfo, int cursorIndex, int selectIndex, out BlittableArrayWrapper ret) { }

	[NativeMethod(Name = "TextSelectionService::GetLastCharacterIndexOnLine")]
	internal static int GetLastCharacterIndexOnLine(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetLineHeight")]
	internal static float GetLineHeight(nint textGenerationInfo, int lineIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetLineNumberFromLogicalIndex")]
	internal static int GetLineNumber(nint textGenerationInfo, int logicalIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetStartOfNextWord")]
	internal static int GetStartOfNextWord(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::GetValidPointIndex")]
	internal static int GetValidPointIndex(nint textGenerationInfo, int index) { }

	[NativeMethod(Name = "TextSelectionService::LineDownCharacterPosition")]
	internal static int LineDownCharacterPosition(nint textGenerationInfo, int originalPos) { }

	[NativeMethod(Name = "TextSelectionService::LineUpCharacterPosition")]
	internal static int LineUpCharacterPosition(nint textGenerationInfo, int originalPos) { }

	[NativeMethod(Name = "TextSelectionService::NextCodePointIndex")]
	internal static int NextCodePointIndex(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::PreviousCodePointIndex")]
	internal static int PreviousCodePointIndex(nint textGenerationInfo, int currentIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectCurrentParagraph")]
	internal static void SelectCurrentParagraph(nint textGenerationInfo, ref int cursorIndex, ref int selectIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectCurrentWord")]
	internal static void SelectCurrentWord(nint textGenerationInfo, int currentIndex, ref int startIndex, ref int endIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectToEndOfParagraph")]
	internal static void SelectToEndOfParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectToNextParagraph")]
	internal static void SelectToNextParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectToPreviousParagraph")]
	internal static void SelectToPreviousParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	[NativeMethod(Name = "TextSelectionService::SelectToStartOfParagraph")]
	internal static void SelectToStartOfParagraph(nint textGenerationInfo, ref int cursorIndex) { }

	[NativeMethod(Name = "TextSelectionService::Substring")]
	internal static string Substring(nint textGenerationInfo, int startIndex, int endIndex) { }

	private static void Substring_Injected(nint textGenerationInfo, int startIndex, int endIndex, out ManagedSpanWrapper ret) { }

}

