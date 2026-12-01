//Type is in global namespace

public class GillaPoseSmoothing : MonoBehaviour
{
	public static bool On; //Field offset: 0x0
	private NetworkApe ape; //Field offset: 0x20
	private GillaHeldApe drawnHeld; //Field offset: 0x28
	private readonly Transform[] parts; //Field offset: 0x30
	private readonly NetworkTransform[] nets; //Field offset: 0x38
	private readonly Vector3[] wrote; //Field offset: 0x40
	private readonly Quaternion[] wroteTurn; //Field offset: 0x48
	private readonly GillaPoseBuffer poses; //Field offset: 0x50
	private float offset; //Field offset: 0x58
	private bool offsetKnown; //Field offset: 0x5C
	private bool stopped; //Field offset: 0x5D
	private bool written; //Field offset: 0x5E
	private int misses; //Field offset: 0x60
	private float mostLate; //Field offset: 0x64
	private float mostTrail; //Field offset: 0x68
	private float nextSay; //Field offset: 0x6C

	public bool Stopped
	{
		 get { } //Length: 8
	}

	public float Trail
	{
		 get { } //Length: 24
	}

	private static GillaPoseSmoothing() { }

	public GillaPoseSmoothing() { }

	public static GillaPoseSmoothing For(NetworkApe ape) { }

	public bool get_Stopped() { }

	public float get_Trail() { }

	private void LateUpdate() { }

	private void Smooth(NetworkRunner runner, float dt) { }

	private void Take(int part, NetworkBehaviourBuffer b) { }

}

