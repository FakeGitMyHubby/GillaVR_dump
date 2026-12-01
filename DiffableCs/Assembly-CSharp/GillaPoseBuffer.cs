//Type is in global namespace

public sealed class GillaPoseBuffer
{
	private sealed class <>c__DisplayClass52_0
	{
		public GillaPoll <>4__this; //Field offset: 0x10
		public string choice; //Field offset: 0x18

		public <>c__DisplayClass52_0() { }

		internal void <Vote>b__0(string json) { }

		internal void <Vote>b__1(string why) { }

	}

	private readonly Snap[][] snaps; //Field offset: 0x10
	private readonly int[] count; //Field offset: 0x18
	private readonly int[] newest; //Field offset: 0x20
	private float play; //Field offset: 0x28
	private float late; //Field offset: 0x2C
	private float <Trail>k__BackingField; //Field offset: 0x30

	public float Late
	{
		 get { } //Length: 8
	}

	public float Moment
	{
		 get { } //Length: 8
	}

	public float Trail
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GillaPoseBuffer() { }

	public void Add(int part, int tick, Vector3 pos, Quaternion rot, int key) { }

	public void Clear() { }

	private static bool Finite(Vector3 v) { }

	private static bool Finite(Quaternion q) { }

	public float get_Late() { }

	public float get_Moment() { }

	public float get_Trail() { }

	public bool Has(int part) { }

	public int Newest(int part) { }

	private static Quaternion Nlerp(Quaternion a, Quaternion b, float t) { }

	public bool Pose(int part, out Vector3 pos, out Quaternion rot) { }

	public bool PoseAt(int part, float tick, out Vector3 pos, out Quaternion rot) { }

	private void set_Trail(float value) { }

	public void Step(float render, float frame) { }

	private static Quaternion Unit(Quaternion q) { }

}

