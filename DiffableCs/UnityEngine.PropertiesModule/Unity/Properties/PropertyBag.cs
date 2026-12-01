namespace Unity.Properties;

public static class PropertyBag
{

	public static void AcceptWithSpecializedVisitor(IPropertyBag<TValue> properties, IPropertyBagVisitor visitor, ref TValue container) { }

	public static IPropertyBag GetPropertyBag(Type type) { }

	public static IPropertyBag<TContainer> GetPropertyBag() { }

	public static void Register(PropertyBag<TElement> propertyBag) { }

	public static bool TryGetPropertyBagForValue(ref TContainer value, out IPropertyBag propertyBag) { }

}

