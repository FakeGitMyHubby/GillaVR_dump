namespace Liv.Lck.Tablet;

public class LckRecordButton : MonoBehaviour
{
	private sealed class <CreateNotification>d__22 : List<Piece>, T, List<Piece>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckNotificationController <>4__this; //Field offset: 0x20
		public NotificationType type; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <CreateNotification>d__22(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private enum State : int
	{
		Idle = null,
		Saving = null,
		Paused = null,
		Recording = null,
		Error = null,
	}

	private ILckService _lckService; //Field offset: 0x20
	private LckDiscreetAudioController _audioController; //Field offset: 0x28
	private TMP_Text _recordButtonText; //Field offset: 0x30
	private LckToggle _recordLckToggle; //Field offset: 0x38
	private Toggle _recordToggle; //Field offset: 0x40
	private BoxCollider _collider; //Field offset: 0x48
	private State _state; //Field offset: 0x50

	public LckRecordButton() { }

	private void EnsureLckService() { }

	private void OnDestroy() { }

	private void OnError() { }

	private void OnRecordingPaused(LckResult result) { }

	private void OnRecordingResumed(LckResult result) { }

	private void OnRecordingSaved(LckResult<RecordingData> result) { }

	private void OnRecordingStarted(LckResult result) { }

	private void OnRecordingStopped(LckResult result) { }

	private Task ResetAfterError() { }

	private void ResetButtonVisuals() { }

	private void Start() { }

	private void Update() { }

	private void UpdateRecordDurationText() { }

}

