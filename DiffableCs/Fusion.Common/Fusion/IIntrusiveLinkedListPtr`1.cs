namespace Fusion;

internal interface IIntrusiveLinkedListPtr`1 : IEnumerator<TResult>
{

	public void AddFirst(T* item) { }

	public void AddLast(T* item) { }

	public void FreeAll() { }

	public T* Next(T* current) { }

	public T* Prev(T* current) { }

	public bool Remove(T* item) { }

	public T* RemoveFirst() { }

	public T*[] ToArray() { }

	public bool TryPeekFirst(out T* first) { }

	public bool TryRemoveFirst(out T* first) { }

}

