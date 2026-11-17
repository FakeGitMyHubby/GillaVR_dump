namespace UnityEngine.TextCore.Text;

[Extension]
internal static class TextCacheEntryNodeExtensions
{

	[Extension]
	public static void SetTextHandle(LinkedListNode<TextCacheEntry> node, TextHandle newTextHandle) { }

	[Extension]
	public static void SetTime(LinkedListNode<TextCacheEntry> node, float newTime) { }

}

