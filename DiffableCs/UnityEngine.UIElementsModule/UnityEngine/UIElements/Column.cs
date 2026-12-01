namespace UnityEngine.UIElements;

public class Column : IEnumerable<X509Extension>
{
	protected internal abstract class TextInputBase : VisualElement
	{
		public static readonly string innerComponentsModifierName; //Field offset: 0x0
		public static readonly string innerTextElementUssClassName; //Field offset: 0x0
		internal static readonly string innerTextElementWithScrollViewUssClassName; //Field offset: 0x0
		public static readonly string horizontalVariantInnerTextElementUssClassName; //Field offset: 0x0
		public static readonly string verticalVariantInnerTextElementUssClassName; //Field offset: 0x0
		public static readonly string verticalHorizontalVariantInnerTextElementUssClassName; //Field offset: 0x0
		public static readonly string innerScrollviewUssClassName; //Field offset: 0x0
		public static readonly string innerViewportUssClassName; //Field offset: 0x0
		public static readonly string innerContentContainerUssClassName; //Field offset: 0x0
		private TextElement <textElement>k__BackingField; //Field offset: 0x0
		internal ScrollView scrollView; //Field offset: 0x0
		internal VisualElement multilineContainer; //Field offset: 0x0
		internal Vector2 scrollOffset; //Field offset: 0x0
		private bool m_ScrollViewWasClamped; //Field offset: 0x0
		private Vector2 lastCursorPos; //Field offset: 0x0
		internal ScrollerVisibility verticalScrollerVisibility; //Field offset: 0x0

		public string text
		{
			 get { } //Length: 32
			 set { } //Length: 108
		}

		public ITextEdition textEdition
		{
			 get { } //Length: 24
		}

		internal TextElement textElement
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ITextSelection textSelection
		{
			 get { } //Length: 24
		}

		private static TextInputBase() { }

		internal TextInputBase() { }

		internal virtual bool AcceptCharacter(char c) { }

		public string get_text() { }

		public ITextEdition get_textEdition() { }

		internal TextElement get_textElement() { }

		public ITextSelection get_textSelection() { }

		private string GetDefaultValueType() { }

		private Vector2 GetScrollOffset(float xOffset, float yOffset, float contentViewportWidth, bool isBackspace, bool widthChanged) { }

		private void MakeSureScrollViewDoesNotLeakEvents(ChangeEvent<float> evt) { }

		internal void MoveFocusToCompositeRoot() { }

		internal void OnInputCustomStyleResolved(CustomStyleResolvedEvent e) { }

		private void RemoveMultilineComponents() { }

		private void RemoveSingleLineComponents() { }

		private void ScrollViewOnGeometryChangedEvent(GeometryChangedEvent e) { }

		public void set_text(string value) { }

		private void set_textElement(TextElement value) { }

		internal void SetMultiline() { }

		private void SetMultilineContainerStyle() { }

		internal void SetScrollViewMode() { }

		internal void SetSingleLine() { }

		internal bool SetVerticalScrollerVisibility(ScrollerVisibility sv) { }

		private void TextElementOnGeometryChangedEvent(GeometryChangedEvent e) { }

		internal void UpdateScrollOffset(bool isBackspace = null) { }

		internal void UpdateScrollOffset(bool isBackspace, bool widthChanged) { }

		internal void UpdateTextFromValue() { }

		internal void UpdateValueFromText() { }

	}

	internal class UxmlObjectFactory
	{

		public UxmlObjectFactory() { }

	}

	internal class UxmlObjectFactory`1
	{

		public UxmlObjectFactory`1() { }

	}

	private static readonly BindingId nameProperty; //Field offset: 0x0
	private static readonly BindingId titleProperty; //Field offset: 0x98
	private static readonly BindingId iconProperty; //Field offset: 0x130
	private static readonly BindingId visibleProperty; //Field offset: 0x1C8
	private static readonly BindingId widthProperty; //Field offset: 0x260
	private static readonly BindingId minWidthProperty; //Field offset: 0x2F8
	private static readonly BindingId maxWidthProperty; //Field offset: 0x390
	private static readonly BindingId sortableProperty; //Field offset: 0x428
	private static readonly BindingId stretchableProperty; //Field offset: 0x4C0
	private static readonly BindingId optionalProperty; //Field offset: 0x558
	private static readonly BindingId resizableProperty; //Field offset: 0x5F0
	private static readonly BindingId headerTemplateProperty; //Field offset: 0x688
	private static readonly BindingId cellTemplateProperty; //Field offset: 0x720
	private string m_Name; //Field offset: 0x10
	private string m_Title; //Field offset: 0x18
	private Background m_Icon; //Field offset: 0x20
	private bool m_Visible; //Field offset: 0x40
	private Length m_Width; //Field offset: 0x44
	private Length m_MinWidth; //Field offset: 0x4C
	private Length m_MaxWidth; //Field offset: 0x54
	private float m_DesiredWidth; //Field offset: 0x5C
	private bool m_Stretchable; //Field offset: 0x60
	private bool m_Sortable; //Field offset: 0x61
	private bool m_Optional; //Field offset: 0x62
	private bool m_Resizable; //Field offset: 0x63
	private VisualTreeAsset m_HeaderTemplate; //Field offset: 0x68
	private VisualTreeAsset m_CellTemplate; //Field offset: 0x70
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x78
	private Columns <collection>k__BackingField; //Field offset: 0x80
	private Action<Column, ColumnDataType> changed; //Field offset: 0x88
	private Action<Column> resized; //Field offset: 0x90

	internal event Action<Column, ColumnDataType> changed
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	internal event Action<Column> resized
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public VisualTreeAsset cellTemplate
	{
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public Columns collection
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal float desiredWidth
	{
		 set { } //Length: 48
	}

	public VisualTreeAsset headerTemplate
	{
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public Background icon
	{
		 get { } //Length: 12
		 set { } //Length: 200
	}

	public Length maxWidth
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	public Length minWidth
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	public bool optional
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public bool resizable
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public bool sortable
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public bool stretchable
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public string title
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public bool visible
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public Length width
	{
		 get { } //Length: 8
		 set { } //Length: 204
	}

	private static Column() { }

	public Column() { }

	internal void add_changed(Action<Column, ColumnDataType> value) { }

	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	internal void add_resized(Action<Column> value) { }

	public VisualTreeAsset get_cellTemplate() { }

	public Columns get_collection() { }

	public VisualTreeAsset get_headerTemplate() { }

	public Background get_icon() { }

	public Length get_maxWidth() { }

	public Length get_minWidth() { }

	public string get_name() { }

	public bool get_optional() { }

	public bool get_resizable() { }

	public bool get_sortable() { }

	public bool get_stretchable() { }

	public string get_title() { }

	public bool get_visible() { }

	public Length get_width() { }

	private void NotifyChange(ColumnDataType type) { }

	private void NotifyPropertyChanged(in BindingId property) { }

	internal void remove_changed(Action<Column, ColumnDataType> value) { }

	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	internal void remove_resized(Action<Column> value) { }

	public void set_cellTemplate(VisualTreeAsset value) { }

	internal void set_collection(Columns value) { }

	internal void set_desiredWidth(float value) { }

	public void set_headerTemplate(VisualTreeAsset value) { }

	public void set_icon(Background value) { }

	public void set_maxWidth(Length value) { }

	public void set_minWidth(Length value) { }

	public void set_name(string value) { }

	public void set_optional(bool value) { }

	public void set_resizable(bool value) { }

	public void set_sortable(bool value) { }

	public void set_stretchable(bool value) { }

	public void set_title(string value) { }

	public void set_visible(bool value) { }

	public void set_width(Length value) { }

}

