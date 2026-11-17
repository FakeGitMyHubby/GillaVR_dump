namespace Fusion;

public interface IPluginBakedDataProvider`1 : T
{

	public T Bake(in PluginBakedDataContext context) { }

	private object Fusion.IPluginBakedDataProvider.Bake(in PluginBakedDataContext context) { }

}

