namespace UnityEngine.UIElements;

internal class UxmlObjectFactoryRegistry
{
	private static Dictionary<string, List<IBaseUxmlObjectFactory>> s_Factories; //Field offset: 0x0

	internal static Dictionary<string, List<IBaseUxmlObjectFactory>> factories
	{
		 get { } //Length: 184
	}

	internal static Dictionary<string, List<IBaseUxmlObjectFactory>> get_factories() { }

	private static void RegisterEngineFactories() { }

	protected static void RegisterFactory(IBaseUxmlObjectFactory factory) { }

	private static void RegisterUserFactories() { }

}

