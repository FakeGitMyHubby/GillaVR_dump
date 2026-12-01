namespace UnityEngine.Rendering;

internal struct GPUArchetypeHandle : T, List<CharDescriptor>
{
	public static readonly GPUArchetypeHandle Invalid; //Field offset: 0x0
	private short <index>k__BackingField; //Field offset: 0x0

	public short index
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool valid
	{
		 get { } //Length: 92
	}

	private static GPUArchetypeHandle() { }

	public int CompareTo(GPUArchetypeHandle other) { }

	public static GPUArchetypeHandle Create(short index) { }

	public bool Equals(GPUArchetypeHandle other) { }

	public short get_index() { }

	public bool get_valid() { }

	public override int GetHashCode() { }

	private void set_index(short value) { }

}

