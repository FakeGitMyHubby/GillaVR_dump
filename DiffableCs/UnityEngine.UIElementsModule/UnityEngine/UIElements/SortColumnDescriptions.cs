namespace UnityEngine.UIElements;

public class SortColumnDescriptions : IEnumerable<VolumeParameter>, T, IEnumerable<XAttribute>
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

	private static readonly BindingId sortColumnDescriptionsProperty; //Field offset: 0x0
	private readonly IList<SortColumnDescription> m_Descriptions; //Field offset: 0x10
	private Action changed; //Field offset: 0x18
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 160
	}

	public bool IsReadOnly
	{
		 get { } //Length: 164
	}

	private static SortColumnDescriptions() { }

	public SortColumnDescriptions() { }

	public void Add(SortColumnDescription item) { }

	public void Clear() { }

	public bool Contains(SortColumnDescription item) { }

	public void CopyTo(SortColumnDescription[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public IEnumerator<SortColumnDescription> GetEnumerator() { }

	public void Insert(int index, SortColumnDescription desc) { }

	private void NotifyPropertyChanged(in BindingId property) { }

	private void OnDescriptionChanged(SortColumnDescription desc) { }

	private void OnDescriptionPropertyChanged(object sender, BindablePropertyChangedEventArgs args) { }

	public bool Remove(SortColumnDescription desc) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

