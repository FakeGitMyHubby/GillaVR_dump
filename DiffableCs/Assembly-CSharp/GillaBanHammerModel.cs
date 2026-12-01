//Type is in global namespace

public class GillaBanHammerModel : MonoBehaviour
{
	public Transform grip; //Field offset: 0x20
	public Transform headMid; //Field offset: 0x28
	public Transform strikeA; //Field offset: 0x30
	public Transform strikeB; //Field offset: 0x38
	public AudioClip[] hitSounds; //Field offset: 0x40
	public AudioClip[] outSounds; //Field offset: 0x48
	private Quaternion gripTurn; //Field offset: 0x50
	private bool measured; //Field offset: 0x60

	public GillaBanHammerModel() { }

	public void PoseIn(Transform hand, float size) { }

}

