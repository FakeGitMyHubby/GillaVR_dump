namespace UnityEngine.TextCore.Text;

internal struct TextCacheEntry
{
	public TextHandle textHandle; //Field offset: 0x0
	public TextInfo textInfo; //Field offset: 0x8
	public float lastTimeInCache; //Field offset: 0x10

	public TextCacheEntry(TextHandle handle, TextInfo info, float time = null) { }

}

