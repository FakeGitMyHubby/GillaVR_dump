namespace Liv.Lck.DependencyInjection;

public class LckDiCollection
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public TaskCompletionSource<object> tcs; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <AsTask>b__0(AsyncOperation _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0`1
	{
		public Func<LckServiceProvider, TService> factory; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal object <AddTransientFactory>b__0(LckServiceProvider p) { }

	}

	private readonly Dictionary<Type, LckDiServiceRegistration> _registrations; //Field offset: 0x10

	public LckDiCollection() { }

	public void AddSingleton() { }

	public void AddSingleton(TService instance) { }

	public void AddSingletonFactory(Func<LckServiceProvider, TService> factory) { }

	public void AddSingletonForward() { }

	public void AddTransient() { }

	public void AddTransientFactory(Func<LckServiceProvider, TService> factory) { }

	public LckServiceProvider Build() { }

	public LckDiServiceRegistration GetRegistration(Type serviceType) { }

	public Dictionary<Type, LckDiServiceRegistration> GetRegistrations() { }

}

