namespace System.Runtime.Diagnostics;

internal sealed class EtwProvider : DiagnosticsEventProvider
{
	private Action invokeControllerCallback; //Field offset: 0x50
	private bool end2EndActivityTracingEnabled; //Field offset: 0x58

	internal Action ControllerCallBack
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal EtwProvider(Guid id) { }

	internal Action get_ControllerCallBack() { }

	protected override void OnControllerCommand() { }

	internal void set_ControllerCallBack(Action value) { }

	internal void SetEnd2EndActivityTracingEnabled(bool isEnd2EndActivityTracingEnabled) { }

	internal bool WriteEvent(ref EventDescriptor eventDescriptor, EventTraceActivity eventTraceActivity, string value1, string value2) { }

	internal bool WriteEvent(ref EventDescriptor eventDescriptor, EventTraceActivity eventTraceActivity, string value1, string value2, string value3) { }

	internal bool WriteEvent(ref EventDescriptor eventDescriptor, EventTraceActivity eventTraceActivity, string value1, string value2, string value3, string value4) { }

}

