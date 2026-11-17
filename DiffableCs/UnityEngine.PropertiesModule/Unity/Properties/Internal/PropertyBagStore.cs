namespace Unity.Properties.Internal;

internal static class PropertyBagStore
{
	private class RevisionProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public RevisionProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Version container) { }

		public override void SetValue(ref Version container, int value) { }

	}

	private static readonly ConcurrentDictionary<Type, IPropertyBag> s_PropertyBags; //Field offset: 0x0
	private static readonly List<Type> s_RegisteredTypes; //Field offset: 0x8
	private static ReflectedPropertyBagProvider s_PropertyBagProvider; //Field offset: 0x10

	private static ReflectedPropertyBagProvider ReflectedPropertyBagProvider
	{
		 get { } //Length: 168
	}

	private static PropertyBagStore() { }

	internal static void AddPropertyBag(IPropertyBag<TContainer> propertyBag) { }

	internal static void CreatePropertyBagProvider() { }

	private static ReflectedPropertyBagProvider get_ReflectedPropertyBagProvider() { }

	internal static IPropertyBag<TContainer> GetPropertyBag() { }

	internal static IPropertyBag GetPropertyBag(Type type) { }

	internal static bool TryGetPropertyBagForValue(ref TValue value, out IPropertyBag propertyBag) { }

}

