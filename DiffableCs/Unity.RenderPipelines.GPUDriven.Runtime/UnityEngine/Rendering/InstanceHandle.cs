namespace UnityEngine.Rendering;

internal struct InstanceHandle : List<ActionBinding>, T
{
	public static readonly InstanceHandle Invalid; //Field offset: 0x0
	private int <index>k__BackingField; //Field offset: 0x0

	public int index
	{
		 get { } //Length: 8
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

	public int get_index() { }

	public bool get_isValid() { }

	public override int GetHashCode() { }

	private void set_index(int value) { }

}

