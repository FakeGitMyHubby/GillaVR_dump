namespace Photon.Realtime;

internal class MonoBehaviourEmpty : MonoBehaviour
{
	private sealed class <<StartCoroutineAndDestroy>g__Routine|0>d : T, PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public <>c__DisplayClass6_0 <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <<StartCoroutineAndDestroy>g__Routine|0>d(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal Action<RegionHandler> onCompleteCall; //Field offset: 0x20
	private RegionHandler obj; //Field offset: 0x28

	public MonoBehaviourEmpty() { }

	public static MonoBehaviourEmpty BuildInstance(string id = null) { }

	public void CompleteOnMainThread(RegionHandler obj) { }

	public void SelfDestroy() { }

	public void StartCoroutineAndDestroy(IEnumerator coroutine) { }

	private void Update() { }

}

