namespace Unity.Collections;

public class GenerateTestsForBurstCompatibilityAttribute : Attribute
{
	internal struct UintFloatUnion
	{
		public uint uintValue; //Field offset: 0x0
		public float floatValue; //Field offset: 0x0

	}

	private Type[] <GenericTypeArguments>k__BackingField; //Field offset: 0x10
	public string RequiredUnityDefine; //Field offset: 0x18
	public BurstCompatibleCompileTarget CompileTarget; //Field offset: 0x20

	public Type[] GenericTypeArguments
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GenerateTestsForBurstCompatibilityAttribute() { }

	public Type[] get_GenericTypeArguments() { }

	public void set_GenericTypeArguments(Type[] value) { }

}

