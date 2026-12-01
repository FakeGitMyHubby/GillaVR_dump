namespace UnityEngine.TextCore.Text;

internal class TextHandlePermanentCache
{
	internal LinkedList<TextCacheEntry> s_Cache; //Field offset: 0x10
	private object syncRoot; //Field offset: 0x18

	public TextHandlePermanentCache() { }

	public void AddToCache(TextHandle textHandle) { }

	public void RemoveFromCache(TextHandle textHandle) { }

	private void ResetEntryState(TextHandle handle) { }

}

