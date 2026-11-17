namespace UnityEngine.InputSystem.Utilities;

internal sealed class SavedStructState`1 : T
{
	public struct Enumerator : Action<BasicNode<T>>, T, Action<Dictionary<string, string>>
	{
		private readonly TValue[] m_Array; //Field offset: 0x0
		private readonly int m_IndexStart; //Field offset: 0x0
		private readonly int m_IndexEnd; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 152
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		internal Enumerator(TValue[] array, int index, int length) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private T m_State; //Field offset: 0x0
	private TypedRestore<T> m_RestoreAction; //Field offset: 0x0
	private Action m_StaticDisposeCurrentState; //Field offset: 0x0

	internal SavedStructState`1(ref T state, TypedRestore<T> restoreAction, Action staticDisposeCurrentState = null) { }

	public void RestoreSavedState() { }

	public void StaticDisposeCurrentState() { }

}

