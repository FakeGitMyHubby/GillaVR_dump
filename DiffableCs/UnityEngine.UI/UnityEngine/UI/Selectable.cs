namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Selectable", 35)]
[DisallowMultipleComponent]
[ExecuteAlways]
[SelectionBase]
[UGUIHelpURL("Selectable")]
public class Selectable : UIBehaviour, T, IEnumerable<T>, T, IEnumerable<T>, T, IEnumerable<T>, T, IEnumerable<TKey>
{
	[CompilerGenerated]
	private sealed class <ClickRepeat>d__59 : T, IEnumerable<TValue>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Scrollbar <>4__this; //Field offset: 0x20
		public Vector2 screenPosition; //Field offset: 0x28
		public Camera camera; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <ClickRepeat>d__59(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum Transition : int
	{
		None = null,
		ColorTint = null,
		SpriteSwap = null,
		Animation = null,
	}

	protected static Selectable[] s_Selectables; //Field offset: 0x0
	protected static int s_SelectableCount; //Field offset: 0x8
	private bool m_EnableCalled; //Field offset: 0x20
	[FormerlySerializedAs("navigation")]
	[SerializeField]
	private Navigation m_Navigation; //Field offset: 0x28
	[FormerlySerializedAs("transition")]
	[SerializeField]
	private Transition m_Transition; //Field offset: 0x50
	[FormerlySerializedAs("colors")]
	[SerializeField]
	private ColorBlock m_Colors; //Field offset: 0x54
	[FormerlySerializedAs("spriteState")]
	[SerializeField]
	private SpriteState m_SpriteState; //Field offset: 0xB0
	[FormerlySerializedAs("animationTriggers")]
	[SerializeField]
	private AnimationTriggers m_AnimationTriggers; //Field offset: 0xD0
	[SerializeField]
	[Tooltip("Can the Selectable be interacted with?")]
	private bool m_Interactable; //Field offset: 0xD8
	[FormerlySerializedAs("highlightGraphic")]
	[FormerlySerializedAs("m_HighlightGraphic")]
	[SerializeField]
	private Graphic m_TargetGraphic; //Field offset: 0xE0
	private bool m_GroupsAllowInteraction; //Field offset: 0xE8
	protected int m_CurrentIndex; //Field offset: 0xEC
	[CompilerGenerated]
	private bool <isPointerInside>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private bool <isPointerDown>k__BackingField; //Field offset: 0xF1
	[CompilerGenerated]
	private bool <hasSelection>k__BackingField; //Field offset: 0xF2
	private readonly List<CanvasGroup> m_CanvasGroupCache; //Field offset: 0xF8

	public static int allSelectableCount
	{
		 get { } //Length: 88
	}

	[Obsolete("Replaced with allSelectablesArray to have better performance when disabling a element", False)]
	public static List<Selectable> allSelectables
	{
		 get { } //Length: 156
	}

	public static Selectable[] allSelectablesArray
	{
		 get { } //Length: 156
	}

	public AnimationTriggers animationTriggers
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Animator animator
	{
		 get { } //Length: 72
	}

	public ColorBlock colors
	{
		 get { } //Length: 16
		 set { } //Length: 128
	}

	protected SelectionState currentSelectionState
	{
		 get { } //Length: 80
	}

	private bool hasSelection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Image image
	{
		 get { } //Length: 124
		 set { } //Length: 8
	}

	public bool interactable
	{
		 get { } //Length: 8
		 set { } //Length: 364
	}

	private bool isPointerDown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private bool isPointerInside
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Navigation navigation
	{
		 get { } //Length: 24
		 set { } //Length: 128
	}

	public SpriteState spriteState
	{
		 get { } //Length: 12
		 set { } //Length: 120
	}

	public Graphic targetGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Transition transition
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private static Selectable() { }

	protected Selectable() { }

	public static int AllSelectablesNoAlloc(Selectable[] selectables) { }

	protected override void Awake() { }

	private void DoSpriteSwap(Sprite newSprite) { }

	protected virtual void DoStateTransition(SelectionState state, bool instant) { }

	private void EvaluateAndTransitionToSelectionState() { }

	public Selectable FindSelectable(Vector3 dir) { }

	public virtual Selectable FindSelectableOnDown() { }

	public virtual Selectable FindSelectableOnLeft() { }

	public virtual Selectable FindSelectableOnRight() { }

	public virtual Selectable FindSelectableOnUp() { }

	public static int get_allSelectableCount() { }

	public static List<Selectable> get_allSelectables() { }

	public static Selectable[] get_allSelectablesArray() { }

	public AnimationTriggers get_animationTriggers() { }

	public Animator get_animator() { }

	public ColorBlock get_colors() { }

	protected SelectionState get_currentSelectionState() { }

	[CompilerGenerated]
	private bool get_hasSelection() { }

	public Image get_image() { }

	public bool get_interactable() { }

	[CompilerGenerated]
	private bool get_isPointerDown() { }

	[CompilerGenerated]
	private bool get_isPointerInside() { }

	public Navigation get_navigation() { }

	public SpriteState get_spriteState() { }

	public Graphic get_targetGraphic() { }

	public Transition get_transition() { }

	private static Vector3 GetPointOnRectEdge(RectTransform rect, Vector2 dir) { }

	protected virtual void InstantClearState() { }

	public bool IsHighlighted() { }

	public virtual bool IsInteractable() { }

	public bool IsPressed() { }

	private void Navigate(AxisEventData eventData, Selectable sel) { }

	private void OnApplicationFocus(bool hasFocus) { }

	protected override void OnCanvasGroupChanged() { }

	public virtual void OnDeselect(BaseEventData eventData) { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public virtual void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerEnter(PointerEventData eventData) { }

	public virtual void OnPointerExit(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	public virtual void OnSelect(BaseEventData eventData) { }

	private void OnSetProperty() { }

	protected override void OnTransformParentChanged() { }

	private bool ParentGroupAllowsInteraction() { }

	public virtual void Select() { }

	public void set_animationTriggers(AnimationTriggers value) { }

	public void set_colors(ColorBlock value) { }

	[CompilerGenerated]
	private void set_hasSelection(bool value) { }

	public void set_image(Image value) { }

	public void set_interactable(bool value) { }

	[CompilerGenerated]
	private void set_isPointerDown(bool value) { }

	[CompilerGenerated]
	private void set_isPointerInside(bool value) { }

	public void set_navigation(Navigation value) { }

	public void set_spriteState(SpriteState value) { }

	public void set_targetGraphic(Graphic value) { }

	public void set_transition(Transition value) { }

	private void StartColorTween(Color targetColor, bool instant) { }

	private void TriggerAnimation(string triggername) { }

}

