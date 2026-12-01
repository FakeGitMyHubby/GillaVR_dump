namespace System.Data;

internal sealed class Listeners`1
{
	private sealed class <>c__DisplayClass86_0
	{
		public ListChangedType changedType; //Field offset: 0x10

		public <>c__DisplayClass86_0() { }

		internal void <MaintainDataView>b__0(DataViewListener listener, ListChangedType type, DataRow row, bool track) { }

	}

	internal delegate Action`4
	{

		public Action`4(object object, nint method) { }

		public virtual void Invoke(T3 arg1, TElem arg2, T1 arg3, T2 arg4) { }

	}

	private readonly List<T1> _listeners; //Field offset: 0x0
	private readonly Func<T1, T1, bool> _filter; //Field offset: 0x0
	private readonly int _objectID; //Field offset: 0x0
	private int _listenerReaderCount; //Field offset: 0x0

	internal bool HasListeners
	{
		 get { } //Length: 32
	}

	internal Listeners`1(int ObjectID, Func<T1, T1, bool> notifyFilter) { }

	internal void Add(T1 listener) { }

	internal bool get_HasListeners() { }

	internal int IndexOfReference(T1 listener) { }

	internal void Notify(K arg1, T arg2, T1 arg3, Action<T1, T1, K, T, T1> action) { }

	internal void Remove(T1 listener) { }

	private void RemoveNullListeners(int nullIndex) { }

}

