namespace UnityEngine.UIElements;

public class FocusController
{
	private static class <>O
	{
		public static ComputeRequiredMarginsDelegate <0>__ComputeHorizontalBlurMargins; //Field offset: 0x0
		public static ApplyFilterPassSettingsDelegate <1>__ApplyBlurSettings; //Field offset: 0x8
		public static ComputeRequiredMarginsDelegate <2>__ComputeVerticalBlurMargins; //Field offset: 0x10
		public static ApplyFilterPassSettingsDelegate <3>__ApplySettings; //Field offset: 0x18

	}

	private readonly IFocusRing <focusRing>k__BackingField; //Field offset: 0x10
	private TextElement m_SelectedTextElement; //Field offset: 0x18
	private List<FocusedElement> m_FocusedElements; //Field offset: 0x20
	private Focusable m_LastFocusedElement; //Field offset: 0x28
	internal Focusable m_LastPendingFocusedElement; //Field offset: 0x30
	private int m_PendingFocusCount; //Field offset: 0x38
	private int <imguiKeyboardControl>k__BackingField; //Field offset: 0x3C

	public Focusable focusedElement
	{
		 get { } //Length: 68
	}

	private IFocusRing focusRing
	{
		 get { } //Length: 8
	}

	internal int imguiKeyboardControl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal TextElement selectedTextElement
	{
		 set { } //Length: 240
	}

	public FocusController(IFocusRing focusRing) { }

	private void AboutToGrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	private void AboutToReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	internal void Blur(Focusable focusable, bool bIsFocusDelegated = null, DispatchMode dispatchMode = null) { }

	internal void BlurLastFocusedElement() { }

	internal void DoFocusChange(Focusable f) { }

	internal Focusable FocusNextInDirection(Focusable currentFocusable, FocusChangeDirection direction) { }

	public Focusable get_focusedElement() { }

	private IFocusRing get_focusRing() { }

	internal int get_imguiKeyboardControl() { }

	internal bool GetFocusableParentForPointerEvent(Focusable target, out Focusable effectiveTarget) { }

	private static void GetFocusTargets(Focusable f, List<FocusedElement> outTargets) { }

	internal Focusable GetLeafFocusedElement() { }

	internal Focusable GetRetargetedFocusedElement(VisualElement retargetAgainst) { }

	private void GrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, bool bIsFocusDelegated, DispatchMode dispatchMode) { }

	public void IgnoreEvent(EventBase evt) { }

	internal bool IsFocused(Focusable f) { }

	private bool IsLocalElement(Focusable f) { }

	internal bool IsPendingFocus(Focusable f) { }

	internal void ProcessPendingFocusChange(Focusable f) { }

	internal void ReevaluateFocus() { }

	private void ReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	internal void set_imguiKeyboardControl(int value) { }

	internal void set_selectedTextElement(TextElement value) { }

	internal void SetFocusToLastFocusedElement() { }

	internal void SwitchFocus(Focusable newFocusedElement, bool bIsFocusDelegated = null, DispatchMode dispatchMode = null) { }

	internal void SwitchFocus(Focusable newFocusedElement, FocusChangeDirection direction, bool bIsFocusDelegated = null, DispatchMode dispatchMode = null) { }

	internal void SwitchFocusOnEvent(Focusable currentFocusable, EventBase e) { }

	internal void SyncIMGUIFocus(int imguiKeyboardControlID, Focusable imguiContainerHavingKeyboardControl, bool forceSwitch) { }

}

