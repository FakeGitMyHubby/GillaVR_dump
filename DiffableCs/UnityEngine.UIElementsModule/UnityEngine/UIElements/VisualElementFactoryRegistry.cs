namespace UnityEngine.UIElements;

internal class VisualElementFactoryRegistry
{
	private static Dictionary<string, List<IUxmlFactory>> s_Factories; //Field offset: 0x0
	private static Dictionary<string, List<IUxmlFactory>> s_MovedTypesFactories; //Field offset: 0x8

	internal static Dictionary<string, List<IUxmlFactory>> factories
	{
		 get { } //Length: 244
	}

	internal static Dictionary<string, List<IUxmlFactory>> get_factories() { }

	internal static string GetMovedUIControlTypeName(Type type, MovedFromAttribute attr) { }

	protected static void RegisterFactory(IUxmlFactory factory) { }

	internal static void RegisterUserFactories() { }

	internal static bool TryGetValue(string fullTypeName, out List<IUxmlFactory> factoryList) { }

}

