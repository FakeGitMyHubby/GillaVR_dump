namespace UnityEngine.Bindings;

internal class NativeConditionalAttribute : Attribute
{
	private string <Condition>k__BackingField; //Field offset: 0x10
	private string <StubReturnStatement>k__BackingField; //Field offset: 0x18

	public string Condition
	{
		 set { } //Length: 8
	}

	public string StubReturnStatement
	{
		 set { } //Length: 8
	}

	public NativeConditionalAttribute(string condition) { }

	public NativeConditionalAttribute(string condition, string stubReturnStatement) { }

	public void set_Condition(string value) { }

	public void set_StubReturnStatement(string value) { }

}

