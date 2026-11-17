namespace UnityEngine.UIElements.Layout;

[DefaultMember("Item")]
internal struct LayoutNode : TValue
{
	private readonly LayoutDataAccess m_Access; //Field offset: 0x0
	private readonly UnmanagedDataHandle m_Handle; //Field offset: 0x38

	internal LayoutCacheData Cache
	{
		 get { } //Length: 88
	}

	private LayoutList<UnmanagedDataHandle> Children
	{
		 get { } //Length: 92
	}

	public float ComputedFlexBasis
	{
		 get { } //Length: 20
	}

	internal ComputedStyle ComputedStyle
	{
		 get { } //Length: 88
	}

	public LayoutConfig Config
	{
		 get { } //Length: 156
		 set { } //Length: 108
	}

	public int Count
	{
		 get { } //Length: 216
	}

	public UnmanagedDataHandle Handle
	{
		 get { } //Length: 8
	}

	public bool HasNewLayout
	{
		 get { } //Length: 160
		 set { } //Length: 192
	}

	public bool IsDirty
	{
		 get { } //Length: 160
		 set { } //Length: 176
	}

	public bool IsUndefined
	{
		 get { } //Length: 100
	}

	public LayoutComputedData Layout
	{
		 get { } //Length: 88
	}

	public float LayoutBorderBottom
	{
		 get { } //Length: 20
	}

	public float LayoutBorderLeft
	{
		 get { } //Length: 68
	}

	public float LayoutBorderRight
	{
		 get { } //Length: 68
	}

	public float LayoutBorderTop
	{
		 get { } //Length: 20
	}

	public float LayoutBottom
	{
		 get { } //Length: 20
	}

	public float LayoutHeight
	{
		 get { } //Length: 20
	}

	public float LayoutMarginBottom
	{
		 get { } //Length: 20
	}

	public float LayoutMarginLeft
	{
		 get { } //Length: 68
	}

	public float LayoutMarginRight
	{
		 get { } //Length: 68
	}

	public float LayoutMarginTop
	{
		 get { } //Length: 20
	}

	public float LayoutPaddingBottom
	{
		 get { } //Length: 20
	}

	public float LayoutPaddingLeft
	{
		 get { } //Length: 68
	}

	public float LayoutPaddingRight
	{
		 get { } //Length: 68
	}

	public float LayoutPaddingTop
	{
		 get { } //Length: 20
	}

	public float LayoutRight
	{
		 get { } //Length: 20
	}

	public float LayoutWidth
	{
		 get { } //Length: 20
	}

	public float LayoutX
	{
		 get { } //Length: 20
	}

	public float LayoutY
	{
		 get { } //Length: 20
	}

	public LayoutNode Parent
	{
		 get { } //Length: 156
		 set { } //Length: 108
	}

	[IsReadOnly]
	private LayoutData ReadOnlyStyle
	{
		 get { } //Length: 184
	}

	public static LayoutNode Undefined
	{
		 get { } //Length: 104
	}

	public bool UsesMeasure
	{
		 get { } //Length: 160
		 set { } //Length: 192
	}

	internal VisualElementTransformData* VisualElementTransformDataPtr
	{
		 get { } //Length: 36
	}

	internal LayoutNode(LayoutDataAccess access, UnmanagedDataHandle handle) { }

	public void CalculateLayout(float width = null, float height = null) { }

	public void Clear() { }

	public bool Equals(LayoutNode other) { }

	public override bool Equals(object obj) { }

	internal LayoutCacheData get_Cache() { }

	private LayoutList<UnmanagedDataHandle> get_Children() { }

	public float get_ComputedFlexBasis() { }

	internal ComputedStyle get_ComputedStyle() { }

	public LayoutConfig get_Config() { }

	public int get_Count() { }

	public UnmanagedDataHandle get_Handle() { }

	public bool get_HasNewLayout() { }

	public bool get_IsDirty() { }

	public bool get_IsUndefined() { }

	public LayoutComputedData get_Layout() { }

	public float get_LayoutBorderBottom() { }

	public float get_LayoutBorderLeft() { }

	public float get_LayoutBorderRight() { }

	public float get_LayoutBorderTop() { }

	public float get_LayoutBottom() { }

	public float get_LayoutHeight() { }

	public float get_LayoutMarginBottom() { }

	public float get_LayoutMarginLeft() { }

	public float get_LayoutMarginRight() { }

	public float get_LayoutMarginTop() { }

	public float get_LayoutPaddingBottom() { }

	public float get_LayoutPaddingLeft() { }

	public float get_LayoutPaddingRight() { }

	public float get_LayoutPaddingTop() { }

	public float get_LayoutRight() { }

	public float get_LayoutWidth() { }

	public float get_LayoutX() { }

	public float get_LayoutY() { }

	public LayoutNode get_Parent() { }

	private LayoutData get_ReadOnlyStyle() { }

	public static LayoutNode get_Undefined() { }

	public bool get_UsesMeasure() { }

	internal VisualElementTransformData* get_VisualElementTransformDataPtr() { }

	public override int GetHashCode() { }

	public Vector2 GetLayoutPosition() { }

	public Rect GetLayoutRect() { }

	public Vector2 GetLayoutSize() { }

	private float GetLayoutValue(float* buffer, LayoutLayoutEdge edge) { }

	public VisualElement GetOwner() { }

	public void Insert(int index, LayoutNode child) { }

	public void MarkDirty() { }

	public void MarkLayoutSeen() { }

	public static bool op_Equality(LayoutNode lhs, LayoutNode rhs) { }

	public static bool op_Inequality(LayoutNode lhs, LayoutNode rhs) { }

	public void RemoveAt(int index) { }

	public void set_Config(LayoutConfig value) { }

	public void set_HasNewLayout(bool value) { }

	public void set_IsDirty(bool value) { }

	public void set_Parent(LayoutNode value) { }

	public void set_UsesMeasure(bool value) { }

	public void SetOwner(VisualElement func) { }

	public void SoftReset() { }

}

