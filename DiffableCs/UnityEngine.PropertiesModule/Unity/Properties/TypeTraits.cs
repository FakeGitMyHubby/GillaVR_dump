namespace Unity.Properties;

public static class TypeTraits
{

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool CanBeNull(Type type) { }

	internal static bool IsAbstractOrInterface(Type type) { }

	public static bool IsContainer(Type type) { }

	internal static bool IsObject(Type type) { }

}

