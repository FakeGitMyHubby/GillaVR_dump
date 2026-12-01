//Type is in global namespace

public class RipButton : MonoBehaviour
{
	private sealed class <SpreadArm>d__181 : T, Func<Type, SerializationEvents>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkBootstrap <>4__this; //Field offset: 0x20
		public string chainPath; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SpreadArm>d__181(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public Action action; //Field offset: 0x20
	public DismemberGroup group; //Field offset: 0x28
	public Transform[] hands; //Field offset: 0x30
	public float radius; //Field offset: 0x38
	private float cooldown; //Field offset: 0x3C
	private Vector3 baseScale; //Field offset: 0x40

	public RipButton() { }

	public void Click() { }

	private void Press() { }

	private void Start() { }

	private void Update() { }

}

