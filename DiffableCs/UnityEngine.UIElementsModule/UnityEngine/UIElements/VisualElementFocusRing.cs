namespace UnityEngine.UIElements;

public class VisualElementFocusRing : T1
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal VisualElementFocusChangeTarget <.cctor>b__9_0() { }

	}

	public enum DefaultFocusOrder : int
	{
		ChildOrder = null,
		PositionXY = null,
		PositionYX = null,
	}

	private readonly VisualElement root; //Field offset: 0x10
	[CompilerGenerated]
	private DefaultFocusOrder <defaultFocusOrder>k__BackingField; //Field offset: 0x18
	private List<FocusRingRecord> m_FocusRing; //Field offset: 0x20

	public DefaultFocusOrder defaultFocusOrder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private FocusController focusController
	{
		 get { } //Length: 32
	}

	public VisualElementFocusRing(VisualElement root, DefaultFocusOrder dfo = null) { }

	private void BuildRingForScopeRecursive(VisualElement ve, ref int scopeIndex, List<FocusRingRecord> scopeList) { }

	private void DoUpdate() { }

	private int FocusRingAutoIndexSort(FocusRingRecord a, FocusRingRecord b) { }

	private int FocusRingSort(FocusRingRecord a, FocusRingRecord b) { }

	[CompilerGenerated]
	public DefaultFocusOrder get_defaultFocusOrder() { }

	private FocusController get_focusController() { }

	private int GetFocusableInternalIndex(Focusable f) { }

	public FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e) { }

	private VisualElement GetNextElementDepthFirst(VisualElement ve) { }

	public Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction) { }

	internal Focusable GetNextFocusableInSequence(Focusable currentFocusable, FocusChangeDirection direction) { }

	internal VisualElement GetNextFocusableInTree(VisualElement currentFocusable) { }

	private VisualElement GetPreviousElementDepthFirst(VisualElement ve) { }

	internal VisualElement GetPreviousFocusableInTree(VisualElement currentFocusable) { }

	[CompilerGenerated]
	public void set_defaultFocusOrder(DefaultFocusOrder value) { }

	private void SortAndFlattenScopeLists(List<FocusRingRecord> rootScopeList) { }

}

