namespace UnityEngine.UIElements.UIR;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRendererJobProcessor.h")]
internal static class JobProcessor
{

	internal static JobHandle ScheduleConvertMeshJobs(nint buffer, int jobCount) { }

	private static void ScheduleConvertMeshJobs_Injected(nint buffer, int jobCount, out JobHandle ret) { }

	internal static JobHandle ScheduleCopyMeshJobs(nint buffer, int jobCount) { }

	private static void ScheduleCopyMeshJobs_Injected(nint buffer, int jobCount, out JobHandle ret) { }

	internal static JobHandle ScheduleNudgeJobs(nint buffer, int jobCount) { }

	private static void ScheduleNudgeJobs_Injected(nint buffer, int jobCount, out JobHandle ret) { }

}

