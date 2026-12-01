namespace System.Configuration;

public class SettingsPropertyCollection : IEquatable<TKey>, T, IEquatable<TKey>
{

	public int Count
	{
		 get { } //Length: 56
	}

	public bool IsSynchronized
	{
		 get { } //Length: 56
	}

	public SettingsProperty Item
	{
		 get { } //Length: 56
	}

	public object SyncRoot
	{
		 get { } //Length: 56
	}

	public SettingsPropertyCollection() { }

	public void Add(SettingsProperty property) { }

	public void Clear() { }

	public object Clone() { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public SettingsProperty get_Item(string name) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	protected virtual void OnAdd(SettingsProperty property) { }

	protected virtual void OnAddComplete(SettingsProperty property) { }

	protected virtual void OnClear() { }

	protected virtual void OnClearComplete() { }

	protected virtual void OnRemove(SettingsProperty property) { }

	protected virtual void OnRemoveComplete(SettingsProperty property) { }

	public void Remove(string name) { }

	public void SetReadOnly() { }

}

