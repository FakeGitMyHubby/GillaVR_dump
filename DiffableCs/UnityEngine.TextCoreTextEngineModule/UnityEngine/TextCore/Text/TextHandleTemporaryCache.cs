namespace UnityEngine.TextCore.Text;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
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

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void RemoveFromCache(TextHandle handle) { }

	internal void ResetEntryState(TextHandle handle) { }

	public void UpdateCurrentFrame() { }

}

