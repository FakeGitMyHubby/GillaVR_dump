namespace Unity.Properties;

public class ReflectedMemberProperty`2
{
	[CompilerGenerated]
	private struct <>c__DisplayClass36_0
	{
		public int index; //Field offset: 0x0
		public int length; //Field offset: 0x4
		public string path; //Field offset: 0x8
		public int state; //Field offset: 0x10

	}

	private delegate GetClassValueAction
	{

		public GetClassValueAction(object object, nint method) { }

		public virtual TValue Invoke(TContainer container) { }

	}

	private delegate GetStructValueAction
	{

		public GetStructValueAction(object object, nint method) { }

		public virtual TValue Invoke(ref TContainer container) { }

	}

	private delegate SetStructValueAction
	{

		public SetStructValueAction(object object, nint method) { }

		public virtual void Invoke(ref TContainer container, TValue value) { }

	}

	private readonly IMemberInfo m_Info; //Field offset: 0x0
	private readonly bool m_IsStructContainerType; //Field offset: 0x0
	private GetStructValueAction<TContainer, TValue> m_GetStructValueAction; //Field offset: 0x0
	private SetStructValueAction<TContainer, TValue> m_SetStructValueAction; //Field offset: 0x0
	private GetClassValueAction<TContainer, TValue> m_GetClassValueAction; //Field offset: 0x0
	private SetClassValueAction<TContainer, TValue> m_SetClassValueAction; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

	public override bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ReflectedMemberProperty`2(IMemberInfo info, string name) { }

	[CompilerGenerated]
	public override bool get_IsReadOnly() { }

	[CompilerGenerated]
	public override string get_Name() { }

	public override TValue GetValue(ref TContainer container) { }

	public override void SetValue(ref TContainer container, TValue value) { }

}

