namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Layout/Native/LayoutModel.h")]
internal struct LayoutData : T2
{
	public static LayoutData Default; //Field offset: 0x0
	public LayoutDirection Direction; //Field offset: 0x0
	public LayoutFlexDirection FlexDirection; //Field offset: 0x4
	public LayoutJustify JustifyContent; //Field offset: 0x8
	public LayoutAlign AlignContent; //Field offset: 0xC
	public LayoutAlign AlignItems; //Field offset: 0x10
	public LayoutAlign AlignSelf; //Field offset: 0x14
	public LayoutPositionType PositionType; //Field offset: 0x18
	public float AspectRatio; //Field offset: 0x1C
	public LayoutWrap FlexWrap; //Field offset: 0x20
	public LayoutOverflow Overflow; //Field offset: 0x24
	public LayoutDisplay Display; //Field offset: 0x28
	public float FlexGrow; //Field offset: 0x2C
	public float FlexShrink; //Field offset: 0x30
	public Length FlexBasis; //Field offset: 0x34
	public FixedBuffer4<float> Border; //Field offset: 0x3C
	public FixedBuffer4<Length> Position; //Field offset: 0x4C
	public FixedBuffer4<Length> Margin; //Field offset: 0x6C
	public FixedBuffer4<Length> Padding; //Field offset: 0x8C
	public FixedBuffer2<Length> MaxDimensions; //Field offset: 0xAC
	public FixedBuffer2<Length> MinDimensions; //Field offset: 0xBC
	public FixedBuffer2<Length> Dimensions; //Field offset: 0xCC

	public Align alignContent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Align alignItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Align alignSelf
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Ratio aspectRatio
	{
		 get { } //Length: 16
		 set { } //Length: 28
	}

	public float borderBottomWidth
	{
		 get { } //Length: 60
		 set { } //Length: 72
	}

	public float borderLeftWidth
	{
		 get { } //Length: 60
		 set { } //Length: 72
	}

	public float borderRightWidth
	{
		 get { } //Length: 60
		 set { } //Length: 72
	}

	public float borderTopWidth
	{
		 get { } //Length: 60
		 set { } //Length: 72
	}

	public Length bottom
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public DisplayStyle display
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length flexBasis
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FlexDirection flexDirection
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float flexGrow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float flexShrink
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Wrap flexWrap
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length height
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Justify justifyContent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length left
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length marginBottom
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length marginLeft
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length marginRight
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length marginTop
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length maxHeight
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length maxWidth
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length minHeight
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length minWidth
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public OverflowInternal overflow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length paddingBottom
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length paddingLeft
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length paddingRight
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length paddingTop
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Position position
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length right
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length top
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	public Length width
	{
		 get { } //Length: 60
		 set { } //Length: 64
	}

	private static LayoutData() { }

	public LayoutData Copy() { }

	public void CopyFrom(ref LayoutData other) { }

	public Align get_alignContent() { }

	public Align get_alignItems() { }

	public Align get_alignSelf() { }

	public Ratio get_aspectRatio() { }

	public float get_borderBottomWidth() { }

	public float get_borderLeftWidth() { }

	public float get_borderRightWidth() { }

	public float get_borderTopWidth() { }

	public Length get_bottom() { }

	public DisplayStyle get_display() { }

	public Length get_flexBasis() { }

	public FlexDirection get_flexDirection() { }

	public float get_flexGrow() { }

	public float get_flexShrink() { }

	public Wrap get_flexWrap() { }

	public Length get_height() { }

	public Justify get_justifyContent() { }

	public Length get_left() { }

	public Length get_marginBottom() { }

	public Length get_marginLeft() { }

	public Length get_marginRight() { }

	public Length get_marginTop() { }

	public Length get_maxHeight() { }

	public Length get_maxWidth() { }

	public Length get_minHeight() { }

	public Length get_minWidth() { }

	public OverflowInternal get_overflow() { }

	public Length get_paddingBottom() { }

	public Length get_paddingLeft() { }

	public Length get_paddingRight() { }

	public Length get_paddingTop() { }

	public Position get_position() { }

	public Length get_right() { }

	public Length get_top() { }

	public Length get_width() { }

	public LayoutData GetDefault() { }

	public void set_alignContent(Align value) { }

	public void set_alignItems(Align value) { }

	public void set_alignSelf(Align value) { }

	public void set_aspectRatio(Ratio value) { }

	public void set_borderBottomWidth(float value) { }

	public void set_borderLeftWidth(float value) { }

	public void set_borderRightWidth(float value) { }

	public void set_borderTopWidth(float value) { }

	public void set_bottom(Length value) { }

	public void set_display(DisplayStyle value) { }

	public void set_flexBasis(Length value) { }

	public void set_flexDirection(FlexDirection value) { }

	public void set_flexGrow(float value) { }

	public void set_flexShrink(float value) { }

	public void set_flexWrap(Wrap value) { }

	public void set_height(Length value) { }

	public void set_justifyContent(Justify value) { }

	public void set_left(Length value) { }

	public void set_marginBottom(Length value) { }

	public void set_marginLeft(Length value) { }

	public void set_marginRight(Length value) { }

	public void set_marginTop(Length value) { }

	public void set_maxHeight(Length value) { }

	public void set_maxWidth(Length value) { }

	public void set_minHeight(Length value) { }

	public void set_minWidth(Length value) { }

	public void set_overflow(OverflowInternal value) { }

	public void set_paddingBottom(Length value) { }

	public void set_paddingLeft(Length value) { }

	public void set_paddingRight(Length value) { }

	public void set_paddingTop(Length value) { }

	public void set_position(Position value) { }

	public void set_right(Length value) { }

	public void set_top(Length value) { }

	public void set_width(Length value) { }

}

