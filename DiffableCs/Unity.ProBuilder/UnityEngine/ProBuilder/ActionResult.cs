namespace UnityEngine.ProBuilder;

public sealed class ActionResult
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	[CompilerGenerated]
	private Status <status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <notification>k__BackingField; //Field offset: 0x18

	public static ActionResult NoSelection
	{
		 get { } //Length: 132
	}

	public string notification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Status status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static ActionResult Success
	{
		 get { } //Length: 128
	}

	public static ActionResult UserCanceled
	{
		 get { } //Length: 132
	}

	public ActionResult(Status status, string notification) { }

	public static bool FromBool(bool success) { }

	public static ActionResult get_NoSelection() { }

	[CompilerGenerated]
	public string get_notification() { }

	[CompilerGenerated]
	public Status get_status() { }

	public static ActionResult get_Success() { }

	public static ActionResult get_UserCanceled() { }

	public static bool op_Implicit(ActionResult res) { }

	[CompilerGenerated]
	private void set_notification(string value) { }

	[CompilerGenerated]
	private void set_status(Status value) { }

	public bool ToBool() { }

}

