namespace UnityEngine.UIElements.Internal;

internal class AutoCompletePathVisitor : TResult, T, TResult, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerUpLinkTagEvent <.cctor>b__0_0() { }

	}

	private struct InspectedTypeScope`1 : TResult
	{
		private VisitContext m_VisitContext; //Field offset: 0x0

		public InspectedTypeScope`1(VisitContext context) { }

		public void Dispose() { }

	}

	private class VisitContext
	{
		[CompilerGenerated]
		private List<PropertyPathInfo> <propertyPathInfos>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly HashSet<Type> <types>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private PropertyPath <current>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <currentDepth>k__BackingField; //Field offset: 0xB0

		public PropertyPath current
		{
			[CompilerGenerated]
			 get { } //Length: 16
			[CompilerGenerated]
			 set { } //Length: 36
		}

		public int currentDepth
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public List<PropertyPathInfo> propertyPathInfos
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public HashSet<Type> types
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public VisitContext() { }

		[CompilerGenerated]
		public PropertyPath get_current() { }

		[CompilerGenerated]
		public int get_currentDepth() { }

		[CompilerGenerated]
		public List<PropertyPathInfo> get_propertyPathInfos() { }

		[CompilerGenerated]
		public HashSet<Type> get_types() { }

		[CompilerGenerated]
		public void set_current(PropertyPath value) { }

		[CompilerGenerated]
		public void set_currentDepth(int value) { }

		[CompilerGenerated]
		public void set_propertyPathInfos(List<PropertyPathInfo> value) { }

	}

	private VisitContext m_VisitContext; //Field offset: 0x10
	[CompilerGenerated]
	private int <maxDepth>k__BackingField; //Field offset: 0x18

	public int maxDepth
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AutoCompletePathVisitor() { }

	[CompilerGenerated]
	public int get_maxDepth() { }

	private bool HasReachedEnd(Type containerType) { }

	public void Reset() { }

	private void Unity.Properties.IListPropertyVisitor.Visit(Property<TContainer, TList> property, ref TContainer container, ref TList list) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	private void Unity.Properties.ITypeVisitor.Visit() { }

	private void VisitPropertyType(Type type) { }

}

