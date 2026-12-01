//Type is in global namespace

public class TornPiece : MonoBehaviour
{
	public static readonly List<TornPiece> All; //Field offset: 0x0
	public AudioClip[] dropSounds; //Field offset: 0x20
	public float life; //Field offset: 0x28
	public float hardHitSpeed; //Field offset: 0x2C
	public float minSpeed; //Field offset: 0x30
	public TornPiece thudsOn; //Field offset: 0x38
	private int thuds; //Field offset: 0x40
	private float cool; //Field offset: 0x44
	private Dictionary<Material, Material> own; //Field offset: 0x48
	private Vector3 bleedsAt; //Field offset: 0x50
	private float bledFrom; //Field offset: 0x5C
	private float nextDrip; //Field offset: 0x60

	private static TornPiece() { }

	public TornPiece() { }

	public void Again() { }

	public void BleedsFrom(Vector3 at) { }

	private void Drip() { }

	private void OnCollisionEnter(Collision c) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public Material[] Own(Material[] mats) { }

	private void Update() { }

}

