namespace UnityEngine.UIElements.UIR;

internal class LinkedPool`1
{
	private readonly Func<T> m_CreateFunc; //Field offset: 0x0
	private readonly Action<T> m_ResetAction; //Field offset: 0x0
	private readonly int m_Limit; //Field offset: 0x0
	private T m_PoolFirst; //Field offset: 0x0
	private int <Count>k__BackingField; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LinkedPool`1(Func<T> createFunc, Action<T> resetAction, int limit = null) { }

	public void Clear() { }

	public T Get() { }

	public int get_Count() { }

	public void Return(T item) { }

	private void set_Count(int value) { }

}

