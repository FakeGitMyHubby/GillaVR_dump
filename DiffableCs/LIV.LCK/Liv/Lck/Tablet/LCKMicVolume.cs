namespace Liv.Lck.Tablet;

[DefaultExecutionOrder(1000)]
public class LCKMicVolume : MonoBehaviour
{
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	private float _incomingVolume; //Field offset: 0x28
	[SerializeField]
	private Image _micVolumeImage; //Field offset: 0x30

	public LCKMicVolume() { }

	private void Awake() { }

	private void Update() { }

}

