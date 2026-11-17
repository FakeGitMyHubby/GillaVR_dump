namespace UnityEngine.UIElements;

public class GenericDropdownMenu : AbstractGenericMenu
{
	internal class MenuItem
	{
		public VisualElement element; //Field offset: 0x10
		public Action action; //Field offset: 0x18
		public Action<object> actionUserData; //Field offset: 0x20

		public MenuItem() { }

	}

	internal enum SliderKey : int
	{
		None = null,
		Lowest = null,
		LowerPage = null,
		Lower = null,
		Higher = null,
		HigherPage = null,
		Highest = null,
	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string itemUssClassName; //Field offset: 0x8
	public static readonly string itemContentUssClassName; //Field offset: 0x10
	public static readonly string labelUssClassName; //Field offset: 0x18
	public static readonly string containerInnerUssClassName; //Field offset: 0x20
	public static readonly string containerOuterUssClassName; //Field offset: 0x28
	public static readonly string checkmarkUssClassName; //Field offset: 0x30
	public static readonly string separatorUssClassName; //Field offset: 0x38
	public static readonly string contentWidthUssClassName; //Field offset: 0x40
	private List<MenuItem> m_Items; //Field offset: 0x10
	private VisualElement m_MenuContainer; //Field offset: 0x18
	private VisualElement m_OuterContainer; //Field offset: 0x20
	private ScrollView m_ScrollView; //Field offset: 0x28
	private VisualElement m_PanelRootVisualContainer; //Field offset: 0x30
	private VisualElement m_TargetElement; //Field offset: 0x38
	private Rect m_DesiredRect; //Field offset: 0x40
	private KeyboardNavigationManipulator m_NavigationManipulator; //Field offset: 0x50
	private float m_PositionTop; //Field offset: 0x58
	private float m_PositionLeft; //Field offset: 0x5C
	private float m_ContentWidth; //Field offset: 0x60
	private bool m_FitContentWidth; //Field offset: 0x64
	private bool m_ShownAboveTarget; //Field offset: 0x65
	[CompilerGenerated]
	private bool <isSingleSelectionDropdown>k__BackingField; //Field offset: 0x66
	[CompilerGenerated]
	private bool <closeOnParentResize>k__BackingField; //Field offset: 0x67
	[CompilerGenerated]
	private Action onClose; //Field offset: 0x68
	private Vector2 m_MousePosition; //Field offset: 0x70

	internal bool closeOnParentResize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VisualElement contentContainer
	{
		 get { } //Length: 32
	}

	internal bool isSingleSelectionDropdown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static GenericDropdownMenu() { }

	public GenericDropdownMenu() { }

	[CompilerGenerated]
	private void <Apply>g__UpdateSelectionDown|56_0(int newIndex, ref <>c__DisplayClass56_0 unnamed_param_1) { }

	[CompilerGenerated]
	private void <Apply>g__UpdateSelectionUp|56_1(int newIndex, ref <>c__DisplayClass56_0 unnamed_param_1) { }

	private bool Apply(KeyboardNavigationOperation op) { }

	private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent) { }

	private void ChangeSelectedIndex(int newIndex, int previousIndex) { }

	private void EnsureVisibilityInParent() { }

	[CompilerGenerated]
	internal bool get_closeOnParentResize() { }

	public VisualElement get_contentContainer() { }

	[CompilerGenerated]
	internal bool get_isSingleSelectionDropdown() { }

	private float GetLargestItemWidth() { }

	private int GetSelectedIndex() { }

	private void Hide(bool giveFocusBack = null) { }

	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	private void OnContainerGeometryChanged(GeometryChangedEvent evt) { }

	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	private void OnFocusOut(FocusOutEvent evt) { }

	private void OnInitialDisplay(GeometryChangedEvent evt) { }

	private void OnParentResized(GeometryChangedEvent evt) { }

	private void OnPointerDown(PointerDownEvent evt) { }

	private void OnPointerMove(PointerMoveEvent evt) { }

	private void OnPointerUp(PointerUpEvent evt) { }

	private void OnTargetElementDetachFromPanel(DetachFromPanelEvent evt) { }

	[CompilerGenerated]
	internal void set_closeOnParentResize(bool value) { }

	[CompilerGenerated]
	internal void set_isSingleSelectionDropdown(bool value) { }

	private void UpdateSelection(VisualElement target) { }

}

