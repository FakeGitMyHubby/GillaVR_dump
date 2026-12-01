namespace UnityEngine.Rendering;

public class PipelineHelpURLAttribute : HelpURLAttribute
{
	private readonly string <pipelineName>k__BackingField; //Field offset: 0x28
	private readonly string <pageName>k__BackingField; //Field offset: 0x30
	private readonly string <pageHash>k__BackingField; //Field offset: 0x38

	private string pageHash
	{
		 get { } //Length: 8
	}

	private string pageName
	{
		 get { } //Length: 8
	}

	private string pipelineName
	{
		 get { } //Length: 8
	}

	public override string URL
	{
		 get { } //Length: 24
	}

	public PipelineHelpURLAttribute(string pipelineName, string pageName, string pageHash = null) { }

	private string get_pageHash() { }

	private string get_pageName() { }

	private string get_pipelineName() { }

	public override string get_URL() { }

}

