//Type is in global namespace

[NetworkBehaviourWeaved(0)]
public class GillaMinePick : NetworkBehaviour
{
	private const float ClangBudget = null; //Field offset: 0x0
	private const float MostSpeed = null; //Field offset: 0x0
	private const float SwingLasts = null; //Field offset: 0x0
	private const float ClangSlack = null; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	[Tooltip("Hits it takes to break the cave's purple crystal ore (the wood pickaxe 5, the metal one 2); the metal ores take as many as their health asks of the damage that makes (MiningDamage).")]
	public int hitsPerOre; //Field offset: 0x70
	[Tooltip("The middle of its head, and its two points, in its own coordinates (GillaSetup: from the model's Tip and Edge).")]
	public Vector3 headMiddle; //Field offset: 0x74
	[Tooltip("The middle of its head, and its two points, in its own coordinates (GillaSetup: from the model's Tip and Edge).")]
	public Vector3 tip; //Field offset: 0x80
	[Tooltip("The middle of its head, and its two points, in its own coordinates (GillaSetup: from the model's Tip and Edge).")]
	public Vector3 edge; //Field offset: 0x8C
	[Tooltip("Where it balances, near the head (its own coordinates).")]
	public Vector3 balance; //Field offset: 0x98
	[Tooltip("How fast its head has to be going to count as a hit on an ore (m/s); and to clang on stone or steel rather than knock.")]
	public float strikeSpeed; //Field offset: 0xA4
	[Tooltip("How fast its head has to be going to count as a hit on an ore (m/s); and to clang on stone or steel rather than knock.")]
	public float clangSpeed; //Field offset: 0xA8
	[Tooltip("How near its head a knock has to be to be the head's (m): near the line from one point through the head's middle to the other (the arms curve down to their points), so a hit with a point counts and the handle's doesn't.")]
	public float headReach; //Field offset: 0xAC
	[Tooltip("Sparks off stone and steel (the metal one's; wood doesn't spark).")]
	public bool sparks; //Field offset: 0xB0
	[Tooltip("Its clangs on stone and on steel (the wood one's are its knocks).")]
	public AudioClip[] stoneSounds; //Field offset: 0xB8
	[Tooltip("Its clangs on stone and on steel (the wood one's are its knocks).")]
	public AudioClip[] metalSounds; //Field offset: 0xC0
	[Range(0, 1)]
	[Tooltip("How loud its sounds are, of as loud as they'd be: in your hand it's by your ear (the owner's pickaxe's were \"way too loud\").")]
	public float loudness; //Field offset: 0xC8
	private Vector3 wasTip; //Field offset: 0xCC
	private Vector3 wasEdge; //Field offset: 0xD8
	private Vector3 swung; //Field offset: 0xE4
	private float swungAt; //Field offset: 0xF0
	private float clangAt; //Field offset: 0xF4
	private bool started; //Field offset: 0xF8
	private readonly Holder holder; //Field offset: 0x100

	private bool Live
	{
		 get { } //Length: 228
	}

	public int MiningDamage
	{
		 get { } //Length: 212
	}

	public float Swing
	{
		 get { } //Length: 120
	}

	public GillaMinePick() { }

	private void Awake() { }

	private void Buzz(float strength, float seconds) { }

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private bool get_Live() { }

	public int get_MiningDamage() { }

	public float get_Swing() { }

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	public void Hit(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private void LateUpdate() { }

	private static float Off(Vector3 p, Vector3 a, Vector3 b) { }

	public bool OnHead(Vector3 at) { }

	[Rpc(7, 7, Key = 612542847)]
	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(612542847)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Clang@Invoker612542847(in RpcInvokeContext context) { }

}

