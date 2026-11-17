namespace Liv.Lck.UI;

public class LckQualitySelector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <FadeSequence>d__19 : T, IComparer<T>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckPhotoModeController <>4__this; //Field offset: 0x20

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
		public <FadeSequence>d__19(int <>1__state) { }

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

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	private QualityOption _currentQualityOption; //Field offset: 0x28
	private int _currentQualityIndex; //Field offset: 0x60
	private List<QualityOption> _qualityOptions; //Field offset: 0x68
	[Obsolete("Only provides recording parameters for the selected quality option, and does not affect  streaming - Use OnQualityOptionChanged instead")]
	public Action<CameraTrackDescriptor> OnQualityOptionSelected; //Field offset: 0x70
	public Action<QualityOption> OnQualityOptionChanged; //Field offset: 0x78
	[SerializeField]
	private UnityEvent<string> _onQualityOptionChanged; //Field offset: 0x80
	[SerializeField]
	private UnityEvent<bool> _onSetQualityButtonIsDisabledState; //Field offset: 0x88

	public LckQualitySelector() { }

	public void GoToNextOption() { }

	public void InitializeOptions(List<QualityOption> qualityOptions) { }

	public void SetQualityButtonIsDisabledState(bool state) { }

	private void UpdateCurrentTrackDescriptor(int index) { }

}

