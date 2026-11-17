namespace System.Reflection;

[ClassInterface(0)]
[ComDefaultInterface(typeof(_Module))]
[ComVisible(True)]
internal class RuntimeModule : Module
{
	internal nint _impl; //Field offset: 0x10
	internal Assembly assembly; //Field offset: 0x18
	internal string fqname; //Field offset: 0x20
	internal string name; //Field offset: 0x28
	internal string scopename; //Field offset: 0x30
	internal bool is_resource; //Field offset: 0x38
	internal int token; //Field offset: 0x3C

	public override Assembly Assembly
	{
		 get { } //Length: 8
	}

	public override string FullyQualifiedName
	{
		 get { } //Length: 8
	}

	public override Guid ModuleVersionId
	{
		 get { } //Length: 16
	}

	public override string ScopeName
	{
		 get { } //Length: 8
	}

	public RuntimeModule() { }

	public override Assembly get_Assembly() { }

	public override string get_FullyQualifiedName() { }

	public override Guid get_ModuleVersionId() { }

	public override string get_ScopeName() { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	private static void GetGuidInternal(nint module, byte[] guid) { }

	internal override Guid GetModuleVersionId() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal RuntimeAssembly GetRuntimeAssembly() { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public override bool IsResource() { }

}

