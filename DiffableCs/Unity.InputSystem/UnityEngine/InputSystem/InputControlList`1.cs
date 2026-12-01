namespace UnityEngine.InputSystem;

public struct InputControlList`1 : IEquatable<RSAEncryptionPadding>, T, IEquatable<Rectangle>, T, IEquatable<ShaderTagId>, T, IEquatable<ShadowDrawingSettings>
{
	private sealed class <GetAllButtonPresses>d__43 : IEquatable<NetworkObjectPacketData>, T, IEquatable<Normal>, T, IEquatable<PlayableOutputHandle>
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetAllButtonPresses>d__43(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<InputControl> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputControl>.GetEnumerator() { }

		private InputControl System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControl>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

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

	public TCompare Item
	{
		 get { } //Length: 252
		 set { } //Length: 244
	}

	public InputControlList`1(Allocator allocator, int initialCapacity = null) { }

	public InputControlList`1(IEnumerable<TCompare> values, Allocator allocator = null) { }

	public InputControlList`1(TCompare[] values) { }

	public void Add(TCompare item) { }

	public void AddRange(IEnumerable<TCompare> list, int count = null, int destinationIndex = null) { }

	public void AddSlice(TProcessor list, int count = null, int destinationIndex = null, int sourceIndex = null) { }

	internal void AppendTo(ref TCompare[] array, ref int count) { }

	public void Clear() { }

	public bool Contains(TCompare item, int startIndex, int count = null) { }

	public bool Contains(TCompare item) { }

	public void CopyTo(TCompare[] array, int arrayIndex) { }

	public void Dispose() { }

	private static TCompare FromIndex(ulong index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public TCompare get_Item(int index) { }

	public IEnumerator<TCompare> GetEnumerator() { }

	public int IndexOf(TCompare item) { }

	public int IndexOf(TCompare item, int startIndex, int count = null) { }

	public void Insert(int index, TCompare item) { }

	public bool Remove(TCompare item) { }

	public void RemoveAt(int index) { }

	public void Resize(int size) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, TCompare value) { }

	public void Sort(int startIndex, int count, TValue comparer) { }

	public void SwapElements(int index1, int index2) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TCompare[] ToArray(bool dispose = null) { }

	private static ulong ToIndex(TCompare control) { }

	public override string ToString() { }

}

