namespace UnityEngine.UIElements;

internal class ATGTextEventHandler
{
	private static readonly Regex s_ATagRegex; //Field offset: 0x0
	private static readonly Regex s_LinkTagRegex; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Dictionary<string, string>> onComplexHyperlinkClicked; //Field offset: 0x10
	private TextElement m_TextElement; //Field offset: 0x10
	private EventCallback<PointerDownEvent> m_LinkTagOnPointerDown; //Field offset: 0x18
	private EventCallback<PointerUpEvent> m_LinkTagOnPointerUp; //Field offset: 0x20
	private EventCallback<PointerMoveEvent> m_LinkTagOnPointerMove; //Field offset: 0x28
	private EventCallback<PointerOutEvent> m_LinkTagOnPointerOut; //Field offset: 0x30
	private EventCallback<PointerUpEvent> m_HyperlinkOnPointerUp; //Field offset: 0x38
	private EventCallback<PointerMoveEvent> m_HyperlinkOnPointerMove; //Field offset: 0x40
	private EventCallback<PointerOverEvent> m_HyperlinkOnPointerOver; //Field offset: 0x48
	private EventCallback<PointerOutEvent> m_HyperlinkOnPointerOut; //Field offset: 0x50
	internal bool isOverridingCursor; //Field offset: 0x58
	internal int currentLinkIDHash; //Field offset: 0x5C

	private static ATGTextEventHandler() { }

	public ATGTextEventHandler(TextElement textElement) { }

	private void AllocateHyperlinkCallbacks() { }

	private void AllocateLinkCallbacks() { }

	private void EnsureTextGenerationInfoIsValid() { }

	private bool HasAllocatedHyperlinkCallbacks() { }

	private bool HasAllocatedLinkCallbacks() { }

	private void HyperlinkOnPointerMove(PointerMoveEvent pme) { }

	private void HyperlinkOnPointerOut(PointerOutEvent evt) { }

	private void HyperlinkOnPointerOver(PointerOverEvent _) { }

	private void HyperlinkOnPointerUp(PointerUpEvent pue) { }

	private static bool IsComplexHyperLink(string link, out Dictionary<string, string> hyperLinkData) { }

	private void LinkTagOnPointerDown(PointerDownEvent pde) { }

	private void LinkTagOnPointerMove(PointerMoveEvent pme) { }

	private void LinkTagOnPointerOut(PointerOutEvent poe) { }

	private void LinkTagOnPointerUp(PointerUpEvent pue) { }

	public void OnDestroy() { }

	internal void RegisterHyperlinkCallbacks() { }

	internal void RegisterLinkTagCallbacks() { }

	private void ResetHoveredTag() { }

	internal void UnRegisterHyperlinkCallbacks() { }

	internal void UnRegisterLinkTagCallbacks() { }

}

