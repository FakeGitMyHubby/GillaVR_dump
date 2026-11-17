namespace UnityEngine.Events;

[UsedByNativeCode]
internal class PersistentCall : T
{
	[FormerlySerializedAs("instance")]
	[SerializeField]
	private Object m_Target; //Field offset: 0x10
	[SerializeField]
	private string m_TargetAssemblyTypeName; //Field offset: 0x18
	[FormerlySerializedAs("methodName")]
	[SerializeField]
	private string m_MethodName; //Field offset: 0x20
	[FormerlySerializedAs("mode")]
	[SerializeField]
	private PersistentListenerMode m_Mode; //Field offset: 0x28
	[FormerlySerializedAs("arguments")]
	[SerializeField]
	private ArgumentCache m_Arguments; //Field offset: 0x30
	[FormerlySerializedAs("m_Enabled")]
	[FormerlySerializedAs("enabled")]
	[SerializeField]
	private UnityEventCallState m_CallState; //Field offset: 0x38

	public ArgumentCache arguments
	{
		 get { } //Length: 8
	}

	public string methodName
	{
		 get { } //Length: 8
	}

	public PersistentListenerMode mode
	{
		 get { } //Length: 8
	}

	public Object target
	{
		 get { } //Length: 8
	}

	public string targetAssemblyTypeName
	{
		 get { } //Length: 180
	}

	public PersistentCall() { }

	public ArgumentCache get_arguments() { }

	public string get_methodName() { }

	public PersistentListenerMode get_mode() { }

	public Object get_target() { }

	public string get_targetAssemblyTypeName() { }

	private static BaseInvokableCall GetObjectCall(Object target, MethodInfo method, ArgumentCache arguments) { }

	public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent) { }

	public bool IsValid() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}

