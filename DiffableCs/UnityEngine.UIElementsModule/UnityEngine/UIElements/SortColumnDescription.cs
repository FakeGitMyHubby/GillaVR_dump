namespace UnityEngine.UIElements;

[UxmlObject]
public class SortColumnDescription : T
{
	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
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

	private static readonly BindingId columnNameProperty; //Field offset: 0x0
	private static readonly BindingId columnIndexProperty; //Field offset: 0x98
	private static readonly BindingId directionProperty; //Field offset: 0x130
	[SerializeField]
	private int m_ColumnIndex; //Field offset: 0x10
	[SerializeField]
	private string m_ColumnName; //Field offset: 0x18
	[SerializeField]
	private SortDirection m_SortDirection; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x28
	[CompilerGenerated]
	private Column <column>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Action<SortColumnDescription> changed; //Field offset: 0x38

	internal event Action<SortColumnDescription> changed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	internal Column column
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty]
	public int columnIndex
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	[CreateProperty]
	public string columnName
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	[CreateProperty]
	public SortDirection direction
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	private static SortColumnDescription() { }

	public SortColumnDescription() { }

	[CompilerGenerated]
	internal void add_changed(Action<SortColumnDescription> value) { }

	[CompilerGenerated]
	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public int get_columnIndex() { }

	public string get_columnName() { }

	public SortDirection get_direction() { }

	private void NotifyPropertyChanged(in BindingId property) { }

	[CompilerGenerated]
	internal void remove_changed(Action<SortColumnDescription> value) { }

	[CompilerGenerated]
	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[CompilerGenerated]
	internal void set_column(Column value) { }

	public void set_columnIndex(int value) { }

	public void set_columnName(string value) { }

	public void set_direction(SortDirection value) { }

}

