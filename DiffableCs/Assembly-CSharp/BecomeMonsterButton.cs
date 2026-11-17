//Type is in global namespace

public class BecomeMonsterButton : MonoBehaviour
{
	[Tooltip("The monster (MonsterCatalog, 1-based); 0 = back to the ape.")]
	public int monster; //Field offset: 0x20
	public Transform[] hands; //Field offset: 0x28
	public float radius; //Field offset: 0x30
	private float cooldown; //Field offset: 0x34
	private Vector3 baseScale; //Field offset: 0x38

	public BecomeMonsterButton() { }

	public void Click() { }

	private void Press() { }

	private void Start() { }

	private void Update() { }

}

