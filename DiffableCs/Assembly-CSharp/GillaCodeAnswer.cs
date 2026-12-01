//Type is in global namespace

public static class GillaCodeAnswer
{
	private sealed class <>c__DisplayClass12_0
	{
		public byte[] stepBloom; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <Over>b__0(ulong address, byte[] into, int count) { }

	}

	public sealed class FileReader : Func<EnumMemberAttribute, string>
	{
		private readonly FileStream file; //Field offset: 0x10

		public FileReader(FileStream file) { }

		public void Dispose() { }

		public bool Read(ulong address, byte[] into, int count) { }

	}

	public sealed class Hasher : T
	{
		private sealed class <StretchCurve>d__143 : T, Func<DataTable, IEnumerable<Type>>, T
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			public GillaCloud <>4__this; //Field offset: 0x20
			private float <beamCube>5__2; //Field offset: 0x28
			private float <wristDust>5__3; //Field offset: 0x2C

			private object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 8
			}

			public <StretchCurve>d__143(int <>1__state) { }

			private bool MoveNext() { }

			private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

			private void System.IDisposable.Dispose() { }

		}

		private readonly HMACSHA256 mac; //Field offset: 0x10
		private readonly List<Piece> pieces; //Field offset: 0x18
		private readonly MemoryRead read; //Field offset: 0x20
		private readonly byte[] buffer; //Field offset: 0x28
		private int piece; //Field offset: 0x30
		private long done; //Field offset: 0x38
		private bool finished; //Field offset: 0x40
		private string <Problem>k__BackingField; //Field offset: 0x48

		public string Problem
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Hasher(byte[] nonce, List<Piece> pieces, MemoryRead read, int sliceBytes = null) { }

		public byte[] Answer() { }

		public void Dispose() { }

		public string get_Problem() { }

		public static Hasher Over(byte[] nonce, byte[] bytes, int sliceBytes = null) { }

		private void set_Problem(string value) { }

		public bool Step() { }

	}

	public sealed class Located
	{
		public List<Piece> pieces; //Field offset: 0x10
		public string why; //Field offset: 0x18
		public FileReader reader; //Field offset: 0x20

		public Located() { }

	}

	public delegate MemoryRead
	{

		public MemoryRead(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ulong address, byte[] into, int count, AsyncCallback callback, object object) { }

		public virtual bool EndInvoke(IAsyncResult result) { }

		public virtual bool Invoke(ulong address, byte[] into, int count) { }

	}

	public struct Piece
	{
		public ulong address; //Field offset: 0x0
		public long length; //Field offset: 0x8

	}


	public static Located AnchorPanel(string step, long line, long ratio) { }

	public static List<Piece> CenterPair(IList<string> depth, long rows, long index, out string phase) { }

	public static List<Piece> Locate(IList<string> maps, long off, long len, out string why) { }

	public static Located LocateInFile(string path, long off, long len) { }

	public static Located LocateInThisGame(long off, long len) { }

	public static bool NoteFingerLayer(ulong rows, byte[] frame, int step) { }

	public static Located NoteOutline(string cell, long pace, long rows) { }

	public static bool PickGlow(ulong edge, byte[] offset, int rows) { }

	public static Located PickWrist(long ring, long frame) { }

	public static Located PoolWaveTotal(long page, long ratio) { }

	public static bool ReadMemory(ulong address, byte[] into, int count) { }

	public static List<Piece> StoreArc(IList<string> hint, long step, long cell, out string line) { }

}

