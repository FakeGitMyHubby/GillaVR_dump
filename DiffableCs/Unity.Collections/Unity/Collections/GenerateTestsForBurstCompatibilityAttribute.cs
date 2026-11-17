namespace Unity.Collections;

[AttributeUsage(236, AllowMultiple = True)]
public class GenerateTestsForBurstCompatibilityAttribute : Attribute
{
	internal struct UintFloatUnion
	{
		public uint uintValue; //Field offset: 0x0
		public float floatValue; //Field offset: 0x0

	}

	[CompilerGenerated]
	private Type[] <GenericTypeArguments>k__BackingField; //Field offset: 0x10
	public string RequiredUnityDefine; //Field offset: 0x18
	public BurstCompatibleCompileTarget CompileTarget; //Field offset: 0x20

	public Type[] GenericTypeArguments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public GenerateTestsForBurstCompatibilityAttribute() { }

	[CompilerGenerated]
	public Type[] get_GenericTypeArguments() { }

	[CompilerGenerated]
	public void set_GenericTypeArguments(Type[] value) { }

}

