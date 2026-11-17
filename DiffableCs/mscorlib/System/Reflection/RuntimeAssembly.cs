namespace System.Reflection;

[ClassInterface(0)]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
internal class RuntimeAssembly : Assembly
{
	private class LazyCAttrData
	{
		internal Assembly assembly; //Field offset: 0x10
		internal nint data; //Field offset: 0x18
		internal uint data_length; //Field offset: 0x20

		public LazyCAttrData() { }

	}

	internal nint _mono_assembly; //Field offset: 0x10
	private object _evidence; //Field offset: 0x18
	internal ResolveEventHolder resolve_event_holder; //Field offset: 0x20
	private object _minimum; //Field offset: 0x28
	private object _optional; //Field offset: 0x30
	private object _refuse; //Field offset: 0x38
	private object _granted; //Field offset: 0x40
	private object _denied; //Field offset: 0x48
	internal bool fromByteArray; //Field offset: 0x50
	internal string assemblyName; //Field offset: 0x58

	public override string CodeBase
	{
		 get { } //Length: 8
	}

	public override string EscapedCodeBase
	{
		 get { } //Length: 8
	}

	public override string FullName
	{
		 get { } //Length: 4
	}

	public override string Location
	{
		 get { } //Length: 36
	}

	internal override nint MonoAssembly
	{
		 get { } //Length: 8
	}

	[ComVisible(False)]
	public override bool ReflectionOnly
	{
		 get { } //Length: 4
	}

	protected RuntimeAssembly() { }

	public override bool Equals(object o) { }

	private static string get_code_base(Assembly a, bool escaped) { }

	public override string get_CodeBase() { }

	public override string get_EscapedCodeBase() { }

	internal static string get_fullname(Assembly a) { }

	public override string get_FullName() { }

	private string get_location() { }

	public override string get_Location() { }

	internal override nint get_MonoAssembly() { }

	public override bool get_ReflectionOnly() { }

	internal static byte[] GetAotId() { }

	internal static bool GetAotIdInternal(byte[] aotid) { }

	internal static string GetCodeBase(Assembly a, bool escaped) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override int GetHashCode() { }

	public override ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	private bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info) { }

	internal nint GetManifestResourceInternal(string name, out int size, out Module module) { }

	public override string[] GetManifestResourceNames() { }

	public override Stream GetManifestResourceStream(string name) { }

	public override Module GetModule(string name) { }

	public override Module[] GetModules(bool getResourceModules) { }

	internal override Module[] GetModulesInternal() { }

	public override AssemblyName GetName(bool copiedName) { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override AssemblyName[] GetReferencedAssemblies() { }

	public override Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	public override string ToString() { }

}

