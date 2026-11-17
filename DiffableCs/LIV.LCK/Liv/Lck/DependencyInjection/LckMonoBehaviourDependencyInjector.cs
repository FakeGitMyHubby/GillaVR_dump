namespace Liv.Lck.DependencyInjection;

public class LckMonoBehaviourDependencyInjector
{
	public enum ServiceLifetime : int
	{
		Transient = null,
		Singleton = null,
	}

	private const BindingFlags _bindingFlags = null; //Field offset: 0x0
	private readonly LckServiceProvider _lckServiceProvider; //Field offset: 0x10

	public LckMonoBehaviourDependencyInjector(LckServiceProvider lckServiceProvider) { }

	public void Inject(MonoBehaviour instance) { }

	private static bool IsInjectable(object obj) { }

}

