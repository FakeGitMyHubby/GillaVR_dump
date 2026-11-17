namespace UnityEngine.InputSystem;

[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
public struct InputControlList`1 : T, T11, T, TRet, T, T11, T
{
	[CompilerGenerated]
	private sealed class <GetAllButtonPresses>d__43 : T, T11, T, T11, T
	{
		private int <>1__state; //Field offset: 0x10
		private InputControl <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private InputEventPtr eventPtr; //Field offset: 0x28
		public InputEventPtr <>3__eventPtr; //Field offset: 0x30
		private float magnitude; //Field offset: 0x38
		public float <>3__magnitude; //Field offset: 0x3C
		private bool buttonControlsOnly; //Field offset: 0x40
		public bool <>3__buttonControlsOnly; //Field offset: 0x41
		private InputEventControlEnumerator <>7__wrap1; //Field offset: 0x48

		private InputControl System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControl>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllButtonPresses>d__43(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<InputControl> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputControl>.GetEnumerator() { }

		[DebuggerHidden]
		private InputControl System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControl>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const ulong kInvalidIndex = null; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0
	private NativeArray<ulong> m_Indices; //Field offset: 0x0
	private readonly Allocator m_Allocator; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 76
		 set { } //Length: 256
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public TControl Item
	{
		 get { } //Length: 252
		 set { } //Length: 244
	}

	public InputControlList`1(Allocator allocator, int initialCapacity = null) { }

	public InputControlList`1(IEnumerable<TControl> values, Allocator allocator = null) { }

	public InputControlList`1(TControl[] values) { }

	public void Add(TControl item) { }

	public void AddRange(IEnumerable<TControl> list, int count = null, int destinationIndex = null) { }

	public void AddSlice(TList list, int count = null, int destinationIndex = null, int sourceIndex = null) { }

	internal void AppendTo(ref TControl[] array, ref int count) { }

	public void Clear() { }

	public bool Contains(TControl item, int startIndex, int count = null) { }

	public bool Contains(TControl item) { }

	public void CopyTo(TControl[] array, int arrayIndex) { }

	public void Dispose() { }

	private static TControl FromIndex(ulong index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public TControl get_Item(int index) { }

	public IEnumerator<TControl> GetEnumerator() { }

	public int IndexOf(TControl item) { }

	public int IndexOf(TControl item, int startIndex, int count = null) { }

	public void Insert(int index, TControl item) { }

	public bool Remove(TControl item) { }

	public void RemoveAt(int index) { }

	public void Resize(int size) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, TControl value) { }

	public void Sort(int startIndex, int count, TCompare comparer) { }

	public void SwapElements(int index1, int index2) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TControl[] ToArray(bool dispose = null) { }

	private static ulong ToIndex(TControl control) { }

	public override string ToString() { }

}

