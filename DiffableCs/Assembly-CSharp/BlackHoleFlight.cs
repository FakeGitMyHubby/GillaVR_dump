//Type is in global namespace

public class BlackHoleFlight : MonoBehaviour
{
	private const float Flies = null; //Field offset: 0x0
	private const float Waits = null; //Field offset: 0x0
	[CompilerGenerated]
	private int <Owner>k__BackingField; //Field offset: 0x20
	private Vector3 velocity; //Field offset: 0x24
	private float t; //Field offset: 0x30
	private bool mine; //Field offset: 0x34
	private bool stopped; //Field offset: 0x35
	private Transform model; //Field offset: 0x38
	private Transform ring; //Field offset: 0x40
	private int mask; //Field offset: 0x48

	public int Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BlackHoleFlight() { }

	public void Begin(PocketBlackHole look, GameObject display, Vector3 v, NetworkApe by) { }

	[CompilerGenerated]
	public int get_Owner() { }

	private static string Path(Transform root, Transform t) { }

	[CompilerGenerated]
	private void set_Owner(int value) { }

	private void Stop() { }

	private void Update() { }

}

