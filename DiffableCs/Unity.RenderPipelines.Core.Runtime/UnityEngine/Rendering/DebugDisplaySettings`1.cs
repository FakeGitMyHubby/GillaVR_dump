namespace UnityEngine.Rendering;

public abstract class DebugDisplaySettings`1 : T8
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Widget> <>9__10_0; //Field offset: 0x8
		public static Action<Widget> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal DebugDisplaySerializer <.cctor>b__13_0() { }

		internal void <LoadFoldoutStates>b__10_0(Widget widget) { }

		internal void <SaveFoldoutStates>b__11_0(Widget widget) { }

	}

	private class IDebugDisplaySettingsDataComparer : T
	{

		public IDebugDisplaySettingsDataComparer() { }

		public bool Equals(IDebugDisplaySettingsData x, IDebugDisplaySettingsData y) { }

		public int GetHashCode(IDebugDisplaySettingsData obj) { }

	}

	private static readonly Lazy<T> s_Instance; //Field offset: 0x0
	protected readonly HashSet<IDebugDisplaySettingsData> m_Settings; //Field offset: 0x0

	public virtual bool AreAnySettingsActive
	{
		 get { } //Length: 484
	}

	public static T Instance
	{
		 get { } //Length: 140
	}

	public virtual bool IsLightingActive
	{
		 get { } //Length: 480
	}

	public virtual bool IsPostProcessingAllowed
	{
		 get { } //Length: 480
	}

	private static DebugDisplaySettings`1() { }

	protected DebugDisplaySettings`1() { }

	protected TData Add(TData newData) { }

	public void ForEach(Action<IDebugDisplaySettingsData> onExecute) { }

	public virtual bool get_AreAnySettingsActive() { }

	public static T get_Instance() { }

	public virtual bool get_IsLightingActive() { }

	public virtual bool get_IsPostProcessingAllowed() { }

	public virtual void Reset() { }

	public virtual bool TryGetScreenClearColor(ref Color color) { }

	private IDebugDisplaySettingsData UnityEngine.Rendering.IDebugDisplaySettings.Add(IDebugDisplaySettingsData newData) { }

}

