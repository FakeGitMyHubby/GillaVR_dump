namespace UnityEngine.Android;

public class PermissionCallbacks : AndroidJavaProxy
{
	private struct JStringBinding : T
	{
		private nint javaString; //Field offset: 0x0
		private nint chars; //Field offset: 0x8
		private int length; //Field offset: 0x10
		private bool ownsRef; //Field offset: 0x14

		public void Dispose() { }

		public override string ToString() { }

	}

	private Action<string> PermissionGranted; //Field offset: 0x20
	private Action<string> PermissionDenied; //Field offset: 0x28
	private Action<string> PermissionDeniedAndDontAskAgain; //Field offset: 0x30
	private Action<string> PermissionRequestDismissed; //Field offset: 0x38

	public event Action<string> PermissionDenied
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<string> PermissionDeniedAndDontAskAgain
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<string> PermissionGranted
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<string> PermissionRequestDismissed
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public PermissionCallbacks() { }

	public void add_PermissionDenied(Action<string> value) { }

	public void add_PermissionDeniedAndDontAskAgain(Action<string> value) { }

	public void add_PermissionGranted(Action<string> value) { }

	public void add_PermissionRequestDismissed(Action<string> value) { }

	public override nint Invoke(string methodName, nint javaArgs) { }

	private void onPermissionResult(nint javaArgs) { }

	public void remove_PermissionDenied(Action<string> value) { }

	public void remove_PermissionDeniedAndDontAskAgain(Action<string> value) { }

	public void remove_PermissionGranted(Action<string> value) { }

	public void remove_PermissionRequestDismissed(Action<string> value) { }

}

