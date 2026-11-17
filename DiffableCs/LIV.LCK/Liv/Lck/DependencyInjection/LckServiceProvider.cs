namespace Liv.Lck.DependencyInjection;

public class LckServiceProvider : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MethodInfo, bool> <>9__3_0; //Field offset: 0x8
		public static Func<ParameterInfo, Type> <>9__3_1; //Field offset: 0x10
		public static Func<MemberInfo, bool> <>9__4_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <Inject>b__3_0(MethodInfo member) { }

		internal Type <Inject>b__3_1(ParameterInfo parameter) { }

		internal bool <IsInjectable>b__4_0(MemberInfo member) { }

	}

	private readonly Dictionary<Type, LckDiServiceRegistration> _registrations; //Field offset: 0x10
	private bool _disposed; //Field offset: 0x18

	internal LckServiceProvider(Dictionary<Type, LckDiServiceRegistration> registrations) { }

	private object CreateInstance(ConstructorInfo[] constructors, LckDiServiceRegistration registration) { }

	public void Dispose() { }

	public T GetService() { }

	public object GetService(Type serviceType) { }

	private object ProvideService(Type serviceType) { }

}

