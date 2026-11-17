namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ConfiguredTaskAwaitable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Task task; //Field offset: 0x10
		public Action continuation; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <OutputWaitEtwEvents>b__0() { }

	}

	private readonly ConfiguredTaskAwaiter m_configuredTaskAwaiter; //Field offset: 0x0

	internal ConfiguredTaskAwaitable(Task task, bool continueOnCapturedContext) { }

	public ConfiguredTaskAwaiter GetAwaiter() { }

}

