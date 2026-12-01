namespace UnityEngine.UIElements.Internal;

internal class AutoCompletePathVisitor : IEnumerator<JToken>, T, IEnumerator<KeyCode>, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerUpLinkTagEvent <.cctor>b__0_0() { }

	}

	private struct InspectedTypeScope`1 : IEnumerator<JToken>
	{
		private VisitContext m_VisitContext; //Field offset: 0x0

		public InspectedTypeScope`1(VisitContext context) { }

		public void Dispose() { }

	}

	private class VisitContext
	{
		private List<PropertyPathInfo> <propertyPathInfos>k__BackingField; //Field offset: 0x10
		private readonly HashSet<Type> <types>k__BackingField; //Field offset: 0x18
		private PropertyPath <current>k__BackingField; //Field offset: 0x20
		private int <currentDepth>k__BackingField; //Field offset: 0xB0

		public PropertyPath current
		{
			 get { } //Length: 16
			 set { } //Length: 36
		}

		public int currentDepth
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public List<PropertyPathInfo> propertyPathInfos
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public HashSet<Type> types
		{
			 get { } //Length: 8
		}

		public VisitContext() { }

		public PropertyPath get_current() { }

		public int get_currentDepth() { }

		public List<PropertyPathInfo> get_propertyPathInfos() { }

		public HashSet<Type> get_types() { }

		public void set_current(PropertyPath value) { }

		public void set_currentDepth(int value) { }

		public void set_propertyPathInfos(List<PropertyPathInfo> value) { }

	}

	private VisitContext m_VisitContext; //Field offset: 0x10
	private int <maxDepth>k__BackingField; //Field offset: 0x18

	public int maxDepth
	{
		 get { } //Length: 8
	}

	public AutoCompletePathVisitor() { }

	public int get_maxDepth() { }

	private bool HasReachedEnd(Type containerType) { }

	public void Reset() { }

	private void Unity.Properties.IListPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container, ref TValue list) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<T> properties, ref T container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TContainer> property, ref TContainer container) { }

	private void Unity.Properties.ITypeVisitor.Visit() { }

	private void VisitPropertyType(Type type) { }

}

