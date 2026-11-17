namespace System;

internal sealed class Gen2GcCallback : CriticalFinalizerObject
{
	private Func<object, bool> _callback; //Field offset: 0x10
	private GCHandle _weakTargetObj; //Field offset: 0x18

	private Gen2GcCallback() { }

	protected override void Finalize() { }

	public static void Register(Func<object, bool> callback, object targetObj) { }

	private void Setup(Func<object, bool> callback, object targetObj) { }

}

