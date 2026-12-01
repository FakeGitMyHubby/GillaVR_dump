namespace UnityEngine.TextCore.Text;

internal class TextHandleTemporaryCache
{
	internal LinkedList<TextCacheEntry> s_Cache; //Field offset: 0x10
	internal int currentFrame; //Field offset: 0x18
	private object syncRoot; //Field offset: 0x20

	public TextHandleTemporaryCache() { }

	public void AddTextInfoToCache(TextHandle textHandle, int hashCode) { }

	public void ClearTemporaryCache() { }

	private void RecycleTextInfoFromCache(TextHandle textHandle) { }

	private void RefreshCaching(TextHandle textHandle) { }

	internal void RemoveFromCache(TextHandle handle) { }

	internal void ResetEntryState(TextHandle handle) { }

	public void UpdateCurrentFrame() { }

}

