namespace UnityEngine.TextCore.Text;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextHandlePermanentCache
{
	internal LinkedList<TextCacheEntry> s_Cache; //Field offset: 0x10
	private object syncRoot; //Field offset: 0x18

	public TextHandlePermanentCache() { }

	public void AddToCache(TextHandle textHandle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public void RemoveFromCache(TextHandle textHandle) { }

	private void ResetEntryState(TextHandle handle) { }

}

