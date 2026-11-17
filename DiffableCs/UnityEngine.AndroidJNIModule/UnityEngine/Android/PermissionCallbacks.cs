namespace UnityEngine.Android;

public class PermissionCallbacks : AndroidJavaProxy
{
	private struct JStringBinding : IEnumerator<ParsedPathComponent>
	{
		private nint javaString; //Field offset: 0x0
		private nint chars; //Field offset: 0x8
		private int length; //Field offset: 0x10
		private bool ownsRef; //Field offset: 0x14

		public void Dispose() { }

		public override string ToString() { }

	}

	[CompilerGenerated]
	private Action<string> PermissionGranted; //Field offset: 0x20
	[CompilerGenerated]
	private Action<string> PermissionDenied; //Field offset: 0x28
	[CompilerGenerated]
	private Action<string> PermissionDeniedAndDontAskAgain; //Field offset: 0x30
	[CompilerGenerated]
	private Action<string> PermissionRequestDismissed; //Field offset: 0x38

	public event Action<string> PermissionDenied
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Obsolete("Unreliable. Query ShouldShowRequestPermissionRationale and use PermissionDenied event.", False)]
	public event Action<string> PermissionDeniedAndDontAskAgain
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<string> PermissionGranted
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<string> PermissionRequestDismissed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public PermissionCallbacks() { }

	[CompilerGenerated]
	public void add_PermissionDenied(Action<string> value) { }

	[CompilerGenerated]
	public void add_PermissionDeniedAndDontAskAgain(Action<string> value) { }

	[CompilerGenerated]
	public void add_PermissionGranted(Action<string> value) { }

	[CompilerGenerated]
	public void add_PermissionRequestDismissed(Action<string> value) { }

	public override nint Invoke(string methodName, nint javaArgs) { }

	private void onPermissionResult(nint javaArgs) { }

	[CompilerGenerated]
	public void remove_PermissionDenied(Action<string> value) { }

	[CompilerGenerated]
	public void remove_PermissionDeniedAndDontAskAgain(Action<string> value) { }

	[CompilerGenerated]
	public void remove_PermissionGranted(Action<string> value) { }

	[CompilerGenerated]
	public void remove_PermissionRequestDismissed(Action<string> value) { }

}

