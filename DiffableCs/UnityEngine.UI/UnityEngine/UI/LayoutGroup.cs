namespace UnityEngine.UI;

[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public abstract class LayoutGroup : UIBehaviour, T, IEnumerable<T>, T
{
	public enum Constraint : int
	{
		Flexible = null,
		FixedColumnCount = null,
		FixedRowCount = null,
	}

	[SerializeField]
	protected RectOffset m_Padding; //Field offset: 0x20
	[SerializeField]
	protected TextAnchor m_ChildAlignment; //Field offset: 0x28
	private RectTransform m_Rect; //Field offset: 0x30
	protected DrivenRectTransformTracker m_Tracker; //Field offset: 0x38
	private Vector2 m_TotalMinSize; //Field offset: 0x3C
	private Vector2 m_TotalPreferredSize; //Field offset: 0x44
	private Vector2 m_TotalFlexibleSize; //Field offset: 0x4C
	private List<RectTransform> m_RectChildren; //Field offset: 0x58

	public TextAnchor childAlignment
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual float flexibleHeight
	{
		 get { } //Length: 8
	}

	public virtual float flexibleWidth
	{
		 get { } //Length: 8
	}

	private bool isRootLayoutGroup
	{
		 get { } //Length: 300
	}

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public virtual float minHeight
	{
		 get { } //Length: 8
	}

	public virtual float minWidth
	{
		 get { } //Length: 8
	}

	public RectOffset padding
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 8
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 8
	}

	protected List<RectTransform> rectChildren
	{
		 get { } //Length: 8
	}

	protected RectTransform rectTransform
	{
		 get { } //Length: 160
	}

	protected LayoutGroup() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public abstract void CalculateLayoutInputVertical() { }

	[IteratorStateMachine(typeof(<DelayedSetDirty>d__57))]
	private IEnumerator DelayedSetDirty(RectTransform rectTransform) { }

	public TextAnchor get_childAlignment() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	private bool get_isRootLayoutGroup() { }

	public virtual int get_layoutPriority() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public RectOffset get_padding() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	protected List<RectTransform> get_rectChildren() { }

	protected RectTransform get_rectTransform() { }

	protected float GetAlignmentOnAxis(int axis) { }

	protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding) { }

	protected float GetTotalFlexibleSize(int axis) { }

	protected float GetTotalMinSize(int axis) { }

	protected float GetTotalPreferredSize(int axis) { }

	protected virtual void OnChildRectTransformDimensionsChange() { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnRectTransformDimensionsChange() { }

	protected virtual void OnTransformChildrenChanged() { }

	public void set_childAlignment(TextAnchor value) { }

	public void set_padding(RectOffset value) { }

	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos) { }

	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size) { }

	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor) { }

	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor) { }

	protected void SetDirty() { }

	public abstract void SetLayoutHorizontal() { }

	protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis) { }

	public abstract void SetLayoutVertical() { }

	protected void SetProperty(ref T currentValue, T newValue) { }

}

