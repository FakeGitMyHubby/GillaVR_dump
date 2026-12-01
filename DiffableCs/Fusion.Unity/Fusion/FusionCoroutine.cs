namespace Fusion;

public sealed class FusionCoroutine : T, List<GillaStrands>, T, List<GillaWaterBalloon>
{
	private readonly IEnumerator _inner; //Field offset: 0x10
	private Action<IAsyncOperation> _completed; //Field offset: 0x18
	private bool <IsDone>k__BackingField; //Field offset: 0x20
	private float <Progress>k__BackingField; //Field offset: 0x24
	private ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x28

	public event Action<IAsyncOperation> Completed
	{
		 add { } //Length: 236
		 remove { } //Length: 168
	}

	public ExceptionDispatchInfo Error
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsDone
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float Progress
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 164
	}

	public FusionCoroutine(IEnumerator inner) { }

	public void add_Completed(Action<IAsyncOperation> value) { }

	public void Dispose() { }

	public ExceptionDispatchInfo get_Error() { }

	public bool get_IsDone() { }

	public float get_Progress() { }

	public void remove_Completed(Action<IAsyncOperation> value) { }

	private void set_Error(ExceptionDispatchInfo value) { }

	private void set_IsDone(bool value) { }

	private void set_Progress(float value) { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

