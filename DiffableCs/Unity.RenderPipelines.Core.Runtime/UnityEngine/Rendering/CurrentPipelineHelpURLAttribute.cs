namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = False)]
[Conditional("UNITY_EDITOR")]
public class CurrentPipelineHelpURLAttribute : HelpURLAttribute
{
	[CompilerGenerated]
	private readonly string <pageName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <pageHash>k__BackingField; //Field offset: 0x30

	private string pageHash
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private string pageName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string URL
	{
		 get { } //Length: 24
	}

	public CurrentPipelineHelpURLAttribute(string pageName, string pageHash = null) { }

	[CompilerGenerated]
	private string get_pageHash() { }

	[CompilerGenerated]
	private string get_pageName() { }

	public override string get_URL() { }

}

