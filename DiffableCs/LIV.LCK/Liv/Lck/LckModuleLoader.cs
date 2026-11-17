namespace Liv.Lck;

public static class LckModuleLoader
{
	private static readonly List<Action<LckDiContainer>> _moduleConfigurators; //Field offset: 0x0

	private static LckModuleLoader() { }

	internal static void Configure(LckDiContainer container) { }

	public static void RegisterModule(Action<LckDiContainer> configure, string name) { }

}

