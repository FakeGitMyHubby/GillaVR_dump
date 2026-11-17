namespace UnityEngine.UIElements.UIR;

internal class LinkedPool`1
{
	private readonly Func<T> m_CreateFunc; //Field offset: 0x0
	private readonly Action<T> m_ResetAction; //Field offset: 0x0
	private readonly int m_Limit; //Field offset: 0x0
	private T m_PoolFirst; //Field offset: 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x0

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LinkedPool`1(Func<T> createFunc, Action<T> resetAction, int limit = null) { }

	public void Clear() { }

	public T Get() { }

	[CompilerGenerated]
	public int get_Count() { }

	public void Return(T item) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

}

