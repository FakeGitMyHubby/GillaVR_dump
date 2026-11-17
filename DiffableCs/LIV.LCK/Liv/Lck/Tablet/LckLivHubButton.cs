namespace Liv.Lck.Tablet;

public class LckLivHubButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ResetAfterApplicationFocus>d__19 : IDictionary<TKey, TValue>, T, IDictionary<K, V>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckTopButtonsController <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <ResetAfterApplicationFocus>d__19(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const long PRODUCTION_APPID = null; //Field offset: 0x0
	[SerializeField]
	private GameObject _livHubButtonGameObject; //Field offset: 0x20

	public LckLivHubButton() { }

	public void OpenMetaStoreApp() { }

	[IteratorStateMachine(typeof(<OpenStoreAppCoroutine>d__4))]
	private IEnumerator OpenStoreAppCoroutine() { }

	private void Start() { }

}

