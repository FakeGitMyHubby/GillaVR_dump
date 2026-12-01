namespace Fusion;

public interface IPluginBakedDataProvider`1 : IReadOnlyCollection<T>
{

	public T Bake(in PluginBakedDataContext context) { }

	private object Fusion.IPluginBakedDataProvider.Bake(in PluginBakedDataContext context) { }

}

