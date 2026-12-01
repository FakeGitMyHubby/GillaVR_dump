namespace UnityEngine.InputSystem.Utilities;

internal struct CallbackArray`1
{
	private bool m_CannotMutateCallbacksArray; //Field offset: 0x0
	private InlinedArray<TValue> m_Callbacks; //Field offset: 0x0
	private InlinedArray<TValue> m_CallbacksToAdd; //Field offset: 0x0
	private InlinedArray<TValue> m_CallbacksToRemove; //Field offset: 0x0

	public TValue Item
	{
		 get { } //Length: 72
	}

	public int length
	{
		 get { } //Length: 8
	}

	public void AddCallback(TValue dlg) { }

	public void Clear() { }

	public TValue get_Item(int index) { }

	public int get_length() { }

	public void LockForChanges() { }

	public void RemoveCallback(TValue dlg) { }

	public void UnlockForChanges() { }

}

