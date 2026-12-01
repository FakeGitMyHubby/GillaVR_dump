namespace UnityEngine.UIElements;

public class SortColumnDescription : T
{
	internal class UxmlObjectFactory
	{

		public UxmlObjectFactory() { }

	}

	internal class UxmlObjectFactory`1
	{

		public UxmlObjectFactory`1() { }

	}

	internal class UxmlObjectTraits`1
	{

		public UxmlObjectTraits`1() { }

	}

	private static readonly BindingId columnNameProperty; //Field offset: 0x0
	private static readonly BindingId columnIndexProperty; //Field offset: 0x98
	private static readonly BindingId directionProperty; //Field offset: 0x130
	private int m_ColumnIndex; //Field offset: 0x10
	private string m_ColumnName; //Field offset: 0x18
	private SortDirection m_SortDirection; //Field offset: 0x20
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x28
	private Column <column>k__BackingField; //Field offset: 0x30
	private Action<SortColumnDescription> changed; //Field offset: 0x38

	internal event Action<SortColumnDescription> changed
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	internal Column column
	{
		 set { } //Length: 8
	}

	public int columnIndex
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	public string columnName
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public SortDirection direction
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	private static SortColumnDescription() { }

	public SortColumnDescription() { }

	internal void add_changed(Action<SortColumnDescription> value) { }

	public void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	public int get_columnIndex() { }

	public string get_columnName() { }

	public SortDirection get_direction() { }

	private void NotifyPropertyChanged(in BindingId property) { }

	internal void remove_changed(Action<SortColumnDescription> value) { }

	public void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	internal void set_column(Column value) { }

	public void set_columnIndex(int value) { }

	public void set_columnName(string value) { }

	public void set_direction(SortDirection value) { }

}

