namespace Fusion;

public sealed class FusionCoroutine : Func<FusionGlobalScriptableObjectSourceAttribute, int>, T, Func<FusionStatisticsRoot, string>, T
{
	private readonly IEnumerator _inner; //Field offset: 0x10
	private Action<IAsyncOperation> _completed; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsDone>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <Progress>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x28

	public event Action<IAsyncOperation> Completed
	{
		 add { } //Length: 236
		 remove { } //Length: 168
	}

	public ExceptionDispatchInfo Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsDone
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float Progress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 164
	}

	public FusionCoroutine(IEnumerator inner) { }

	public void add_Completed(Action<IAsyncOperation> value) { }

	public void Dispose() { }

	[CompilerGenerated]
	public ExceptionDispatchInfo get_Error() { }

	[CompilerGenerated]
	public bool get_IsDone() { }

	[CompilerGenerated]
	public float get_Progress() { }

	public void remove_Completed(Action<IAsyncOperation> value) { }

	[CompilerGenerated]
	private void set_Error(ExceptionDispatchInfo value) { }

	[CompilerGenerated]
	private void set_IsDone(bool value) { }

	[CompilerGenerated]
	private void set_Progress(float value) { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

