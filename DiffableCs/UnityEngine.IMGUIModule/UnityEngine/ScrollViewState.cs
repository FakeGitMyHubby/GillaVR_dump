namespace UnityEngine;

internal class ScrollViewState
{
	public Rect visibleRect; //Field offset: 0x10
	public Rect viewRect; //Field offset: 0x20
	public Vector2 scrollPosition; //Field offset: 0x30
	public bool apply; //Field offset: 0x38

	[RequiredByNativeCode]
	public ScrollViewState() { }

	private Vector2 ScrollNeeded(Rect pos) { }

	public bool ScrollTowards(Rect pos, float maxDelta) { }

}

