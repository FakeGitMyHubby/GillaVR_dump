namespace UnityEngine.UI;

public class FontData : T
{
	private Font m_Font; //Field offset: 0x10
	private int m_FontSize; //Field offset: 0x18
	private FontStyle m_FontStyle; //Field offset: 0x1C
	private bool m_BestFit; //Field offset: 0x20
	private int m_MinSize; //Field offset: 0x24
	private int m_MaxSize; //Field offset: 0x28
	private TextAnchor m_Alignment; //Field offset: 0x2C
	private bool m_AlignByGeometry; //Field offset: 0x30
	private bool m_RichText; //Field offset: 0x31
	private HorizontalWrapMode m_HorizontalOverflow; //Field offset: 0x34
	private VerticalWrapMode m_VerticalOverflow; //Field offset: 0x38
	private float m_LineSpacing; //Field offset: 0x3C

	public bool alignByGeometry
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextAnchor alignment
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool bestFit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static FontData defaultFontData
	{
		 get { } //Length: 144
	}

	public Font font
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int fontSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FontStyle fontStyle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public HorizontalWrapMode horizontalOverflow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float lineSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int maxSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int minSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool richText
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VerticalWrapMode verticalOverflow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FontData() { }

	public bool get_alignByGeometry() { }

	public TextAnchor get_alignment() { }

	public bool get_bestFit() { }

	public static FontData get_defaultFontData() { }

	public Font get_font() { }

	public int get_fontSize() { }

	public FontStyle get_fontStyle() { }

	public HorizontalWrapMode get_horizontalOverflow() { }

	public float get_lineSpacing() { }

	public int get_maxSize() { }

	public int get_minSize() { }

	public bool get_richText() { }

	public VerticalWrapMode get_verticalOverflow() { }

	public void set_alignByGeometry(bool value) { }

	public void set_alignment(TextAnchor value) { }

	public void set_bestFit(bool value) { }

	public void set_font(Font value) { }

	public void set_fontSize(int value) { }

	public void set_fontStyle(FontStyle value) { }

	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	public void set_lineSpacing(float value) { }

	public void set_maxSize(int value) { }

	public void set_minSize(int value) { }

	public void set_richText(bool value) { }

	public void set_verticalOverflow(VerticalWrapMode value) { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

