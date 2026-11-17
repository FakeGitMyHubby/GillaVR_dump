namespace Unity.Properties.Internal;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal static class PropertyBagLazyInitialization
{
	private static readonly Dictionary<Type, Func<IPropertyBag>> s_LazyPropertyBagRegistrations; //Field offset: 0x0

	private static PropertyBagLazyInitialization() { }

	public static void AddLazyRegistration(Type type, Func<IPropertyBag> registration) { }

	public static bool HasLazyRegistration(Type type) { }

	public static void RemoveRegistration(Type type) { }

	public static bool TryGetRegistrationDelegate(Type type, out Func<IPropertyBag> registrationDelegate) { }

}

