namespace UnityEngine.Rendering.RenderGraphModule;

[Flags]
internal enum RenderGraphState : int
{
	Idle = null,
	RecordingGraph = null,
	RecordingPass = null,
	Executing = null,
	Active = null,
}

