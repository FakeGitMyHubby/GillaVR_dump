namespace UnityEngine.Rendering;

internal struct InstanceHandle : T, IEnumerable<TSource>
{
	public static readonly InstanceHandle Invalid; //Field offset: 0x0
	[CompilerGenerated]
	private int <index>k__BackingField; //Field offset: 0x0

	public int index
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool isValid
	{
		 get { } //Length: 92
	}

	private static InstanceHandle() { }

	public int CompareTo(InstanceHandle other) { }

	public static InstanceHandle Create(int index) { }

	public bool Equals(InstanceHandle other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_index() { }

	public bool get_isValid() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_index(int value) { }

}

