//Type is in global namespace

[RequireComponent(typeof(Rigidbody))]
public class TornPiece : MonoBehaviour
{
	public AudioClip[] dropSounds; //Field offset: 0x20
	[Tooltip("Seconds till it's gone.")]
	public float life; //Field offset: 0x28
	[Tooltip("Impact speed (m/s) for a full-volume thud.")]
	public float hardHitSpeed; //Field offset: 0x2C
	[Tooltip("Slower than this (m/s) is a roll, not a landing - no sound.")]
	public float minSpeed; //Field offset: 0x30
	[HideInInspector]
	public TornPiece thudsOn; //Field offset: 0x38
	private int thuds; //Field offset: 0x40
	private float cool; //Field offset: 0x44
	private Dictionary<Material, Material> own; //Field offset: 0x48

	public TornPiece() { }

	public void Again() { }

	private void OnCollisionEnter(Collision c) { }

	private void OnDestroy() { }

	public Material[] Own(Material[] mats) { }

	private void Update() { }

}

