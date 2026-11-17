namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[UxmlObject]
public class Columns : T, T2, T, T2
{
	public enum StretchMode : int
	{
		Grow = null,
		GrowAndFill = null,
	}

	[Obsolete("UxmlObjectFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory
	{

		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory`1
	{

		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectTraits`1
	{

		public UxmlObjectTraits`1() { }

	}

	private static readonly BindingId primaryColumnNameProperty; //Field offset: 0x0
	private static readonly BindingId reorderableProperty; //Field offset: 0x98
	private static readonly BindingId resizableProperty; //Field offset: 0x130
	private static readonly BindingId resizePreviewProperty; //Field offset: 0x1C8
	private static readonly BindingId stretchModeProperty; //Field offset: 0x260
	private static readonly BindingId columnsProperty; //Field offset: 0x2F8
	private IList<Column> m_Columns; //Field offset: 0x10
	private List<Column> m_DisplayColumns; //Field offset: 0x18
	private List<Column> m_VisibleColumns; //Field offset: 0x20
	private bool m_VisibleColumnsDirty; //Field offset: 0x28
	private StretchMode m_StretchMode; //Field offset: 0x2C
	private bool m_Reorderable; //Field offset: 0x30
	private bool m_Resizable; //Field offset: 0x31
	private bool m_ResizePreview; //Field offset: 0x32
	private string m_PrimaryColumnName; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x40
	[CompilerGenerated]
	private Action<ColumnsDataType> changed; //Field offset: 0x48
	[CompilerGenerated]
	private Action<Column, int> columnAdded; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Column> columnRemoved; //Field offset: 0x58
	[CompilerGenerated]
	private Action<Column, ColumnDataType> columnChanged; //Field offset: 0x60
	[CompilerGenerated]
	private Action<Column> columnResized; //Field offset: 0x68

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[CreateProperty]
	internal IList<Column> columns
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 160
	}

	public bool IsReadOnly
	{
		 get { } //Length: 164
	}

	[CreateProperty]
	public string primaryColumnName
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	[CreateProperty]
	public bool reorderable
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	[CreateProperty]
	public bool resizable
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	[CreateProperty]
	public bool resizePreview
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	[CreateProperty]
	public StretchMode stretchMode
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	private static Columns() { }

	public Columns() { }

	public void Add(Column item) { }

	[CompilerGenerated]
	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public void Clear() { }

	public bool Contains(Column item) { }

	public void CopyTo(Column[] array, int arrayIndex) { }

	private void DirtyVisibleColumns() { }

	internal IList<Column> get_columns() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public string get_primaryColumnName() { }

	public bool get_reorderable() { }

	public bool get_resizable() { }

	public bool get_resizePreview() { }

	public StretchMode get_stretchMode() { }

	public IEnumerator<Column> GetEnumerator() { }

	public void Insert(int index, Column column) { }

	private void NotifyChange(ColumnsDataType type) { }

	private void NotifyPropertyChanged(in BindingId property) { }

	private void OnColumnChanged(Column column, ColumnDataType type) { }

	private void OnColumnPropertyChanged(object sender, BindablePropertyChangedEventArgs args) { }

	private void OnColumnResized(Column column) { }

	public bool Remove(Column column) { }

	[CompilerGenerated]
	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public void set_primaryColumnName(string value) { }

	public void set_reorderable(bool value) { }

	public void set_resizable(bool value) { }

	public void set_resizePreview(bool value) { }

	public void set_stretchMode(StretchMode value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

