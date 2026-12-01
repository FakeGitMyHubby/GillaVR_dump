namespace UnityEngine.InputSystem.Utilities;

internal sealed class SavedStructState`1 : IList<NetSyncVoipAttenuationValue>
{
	public struct Enumerator : T, IList<LinkedAccount>, T
	{
		private readonly TList[] m_Array; //Field offset: 0x0
		private readonly int m_IndexStart; //Field offset: 0x0
		private readonly int m_IndexEnd; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public TList Current
		{
			 get { } //Length: 152
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		internal Enumerator(TList[] array, int index, int length) { }

		public void Dispose() { }

		public TList get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private TValue m_State; //Field offset: 0x0
	private TypedRestore<TValue> m_RestoreAction; //Field offset: 0x0
	private Action m_StaticDisposeCurrentState; //Field offset: 0x0

	internal SavedStructState`1(ref TValue state, TypedRestore<TValue> restoreAction, Action staticDisposeCurrentState = null) { }

	public void RestoreSavedState() { }

	public void StaticDisposeCurrentState() { }

}

