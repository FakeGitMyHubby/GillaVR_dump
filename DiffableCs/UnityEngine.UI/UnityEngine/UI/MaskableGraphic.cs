namespace UnityEngine.UI;

public abstract class MaskableGraphic : Graphic, T, IEnumerable<TKey>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ILayoutElement, float> <>9__3_0; //Field offset: 0x8
		public static Func<ILayoutElement, float> <>9__4_0; //Field offset: 0x10
		public static Func<ILayoutElement, float> <>9__4_1; //Field offset: 0x18
		public static Func<ILayoutElement, float> <>9__5_0; //Field offset: 0x20
		public static Func<ILayoutElement, float> <>9__6_0; //Field offset: 0x28
		public static Func<ILayoutElement, float> <>9__7_0; //Field offset: 0x30
		public static Func<ILayoutElement, float> <>9__7_1; //Field offset: 0x38
		public static Func<ILayoutElement, float> <>9__8_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal float <GetFlexibleHeight>b__8_0(ILayoutElement e) { }

		internal float <GetFlexibleWidth>b__5_0(ILayoutElement e) { }

		internal float <GetMinHeight>b__6_0(ILayoutElement e) { }

		internal float <GetMinWidth>b__3_0(ILayoutElement e) { }

		internal float <GetPreferredHeight>b__7_0(ILayoutElement e) { }

		internal float <GetPreferredHeight>b__7_1(ILayoutElement e) { }

		internal float <GetPreferredWidth>b__4_0(ILayoutElement e) { }

		internal float <GetPreferredWidth>b__4_1(ILayoutElement e) { }

	}

	protected bool m_ShouldRecalculateStencil; //Field offset: 0xA1
	protected Material m_MaskMaterial; //Field offset: 0xA8
	private RectMask2D m_ParentMask; //Field offset: 0xB0
	[SerializeField]
	private bool m_Maskable; //Field offset: 0xB8
	private bool m_IsMaskingGraphic; //Field offset: 0xB9
	[EditorBrowsable(1)]
	[Obsolete("Not used anymore.", True)]
	protected bool m_IncludeForMasking; //Field offset: 0xBA
	[SerializeField]
	private CullStateChangedEvent m_OnCullStateChanged; //Field offset: 0xC0
	[EditorBrowsable(1)]
	[Obsolete("Not used anymore", True)]
	protected bool m_ShouldRecalculate; //Field offset: 0xC8
	protected int m_StencilValue; //Field offset: 0xCC
	private readonly Vector3[] m_Corners; //Field offset: 0xD0

	public bool isMaskingGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool maskable
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public CullStateChangedEvent onCullStateChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private Rect rootCanvasRect
	{
		 get { } //Length: 496
	}

	protected MaskableGraphic() { }

	public virtual void Cull(Rect clipRect, bool validRect) { }

	public bool get_isMaskingGraphic() { }

	public bool get_maskable() { }

	public CullStateChangedEvent get_onCullStateChanged() { }

	private Rect get_rootCanvasRect() { }

	public virtual Material GetModifiedMaterial(Material baseMaterial) { }

	protected override void OnCanvasHierarchyChanged() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnTransformParentChanged() { }

	[EditorBrowsable(1)]
	[Obsolete("Not used anymore.", True)]
	public virtual void ParentMaskStateChanged() { }

	public override bool Raycast(Vector2 sp, Camera eventCamera) { }

	public virtual void RecalculateClipping() { }

	public virtual void RecalculateMasking() { }

	public void set_isMaskingGraphic(bool value) { }

	public void set_maskable(bool value) { }

	public void set_onCullStateChanged(CullStateChangedEvent value) { }

	public virtual void SetClipRect(Rect clipRect, bool validRect) { }

	public virtual void SetClipSoftness(Vector2 clipSoftness) { }

	private GameObject UnityEngine.UI.IClippable.get_gameObject() { }

	private void UpdateClipParent() { }

	private void UpdateCull(bool cull) { }

}

