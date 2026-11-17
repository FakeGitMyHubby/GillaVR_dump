namespace System.Data;

internal sealed class Listeners`1
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		public ListChangedType changedType; //Field offset: 0x10

		public <>c__DisplayClass86_0() { }

		internal void <MaintainDataView>b__0(DataViewListener listener, ListChangedType type, DataRow row, bool track) { }

	}

	internal delegate Action`4
	{

		public Action`4(object object, nint method) { }

		public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	}

	private readonly List<TElem> _listeners; //Field offset: 0x0
	private readonly Func<TElem, TElem, bool> _filter; //Field offset: 0x0
	private readonly int _objectID; //Field offset: 0x0
	private int _listenerReaderCount; //Field offset: 0x0

	internal bool HasListeners
	{
		 get { } //Length: 32
	}

	internal Listeners`1(int ObjectID, Func<TElem, TElem, bool> notifyFilter) { }

	internal void Add(TElem listener) { }

	internal bool get_HasListeners() { }

	internal int IndexOfReference(TElem listener) { }

	internal void Notify(T1 arg1, T2 arg2, T3 arg3, Action<TElem, TElem, T1, T2, T3> action) { }

	internal void Remove(TElem listener) { }

	private void RemoveNullListeners(int nullIndex) { }

}

