namespace Liv.Lck.DependencyInjection;

public class LckDiContainer : MonoBehaviour
{
	private static LckDiContainer _instance; //Field offset: 0x0

	public static LckDiContainer Instance
	{
		 get { } //Length: 532
	}

	public LckDiContainer() { }

	public void AddSingleton() { }

	public void AddSingleton(TService instance) { }

	public void AddSingletonFactory(Func<LckServiceProvider, TImplementation> factory) { }

	public void AddSingletonForward() { }

	public void AddTransient() { }

	public void AddTransientFactory(Func<LckServiceProvider, TService> factory) { }

	private void Awake() { }

	public void Build() { }

	public static LckDiContainer get_Instance() { }

	public LckMonoBehaviourDependencyInjector GetInjector() { }

	public TService GetService() { }

	public bool HasService() { }

	private void OnDestroy() { }

}

