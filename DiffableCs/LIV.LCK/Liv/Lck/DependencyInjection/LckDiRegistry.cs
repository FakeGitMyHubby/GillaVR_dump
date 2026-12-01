namespace Liv.Lck.DependencyInjection;

public class LckDiRegistry
{
	private static LckDiRegistry _instance; //Field offset: 0x0
	private LckDiCollection _collection; //Field offset: 0x10
	private LckServiceProvider _provider; //Field offset: 0x18
	private LckMonoBehaviourDependencyInjector _lckMonoBehaviourDependencyInjector; //Field offset: 0x20

	public static LckDiRegistry Instance
	{
		 get { } //Length: 120
	}

	public LckDiRegistry() { }

	public void AddSingleton() { }

	public void AddSingleton(TService instance) { }

	public void AddSingletonFactory(Func<LckServiceProvider, TImplementation> factory) { }

	public void AddSingletonForward() { }

	public void AddTransient() { }

	public void AddTransientFactory(Func<LckServiceProvider, TService> factory) { }

	public void Build() { }

	public static LckDiRegistry get_Instance() { }

	public LckMonoBehaviourDependencyInjector GetInjector() { }

	public Dictionary<Type, LckDiServiceRegistration> GetRegistrations() { }

	public TService GetService() { }

	public bool HasService() { }

	public void Reset() { }

}

