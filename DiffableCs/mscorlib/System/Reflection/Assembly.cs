namespace System.Reflection;

[ClassInterface(0)]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
public class Assembly : T, TSource, T
{
	private delegate AddEventAdapter
	{

		public AddEventAdapter(object object, nint method) { }

		public virtual void Invoke(object _this, Delegate dele) { }

	}

	internal class ResolveEventHolder
	{

		public ResolveEventHolder() { }

	}


	public virtual string CodeBase
	{
		 get { } //Length: 56
	}

	public virtual IEnumerable<TypeInfo> DefinedTypes
	{
		[IteratorStateMachine(typeof(<get_DefinedTypes>d__120))]
		 get { } //Length: 128
	}

	public virtual string EscapedCodeBase
	{
		 get { } //Length: 56
	}

	public virtual string FullName
	{
		 get { } //Length: 56
	}

	public virtual bool IsDynamic
	{
		 get { } //Length: 8
	}

	[MonoTODO]
	public bool IsFullyTrusted
	{
		 get { } //Length: 8
	}

	public virtual string Location
	{
		 get { } //Length: 56
	}

	internal virtual nint MonoAssembly
	{
		 get { } //Length: 56
	}

	[ComVisible(False)]
	public virtual bool ReflectionOnly
	{
		 get { } //Length: 56
	}

	public Assembly() { }

	private static Exception CreateNIE() { }

	public override bool Equals(object o) { }

	public virtual string get_CodeBase() { }

	[IteratorStateMachine(typeof(<get_DefinedTypes>d__120))]
	public virtual IEnumerable<TypeInfo> get_DefinedTypes() { }

	public virtual string get_EscapedCodeBase() { }

	public virtual string get_FullName() { }

	public virtual bool get_IsDynamic() { }

	public bool get_IsFullyTrusted() { }

	public virtual string get_Location() { }

	internal virtual nint get_MonoAssembly() { }

	public virtual bool get_ReflectionOnly() { }

	public static Assembly GetAssembly(Type type) { }

	public static Assembly GetCallingAssembly() { }

	public virtual object[] GetCustomAttributes(bool inherit) { }

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public static Assembly GetEntryAssembly() { }

	public static Assembly GetExecutingAssembly() { }

	private AssemblyNameFlags GetFlags() { }

	public override int GetHashCode() { }

	public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	public virtual string[] GetManifestResourceNames() { }

	public virtual Stream GetManifestResourceStream(string name) { }

	internal Stream GetManifestResourceStream(string name, ref StackCrawlMark stackMark, bool skipSecurityCheck) { }

	internal Stream GetManifestResourceStream(Type type, string name, bool skipSecurityCheck, ref StackCrawlMark stackMark) { }

	public virtual Module GetModule(string name) { }

	public Module[] GetModules() { }

	public virtual Module[] GetModules(bool getResourceModules) { }

	internal virtual Module[] GetModulesInternal() { }

	public virtual AssemblyName GetName(bool copiedName) { }

	public virtual AssemblyName GetName() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal byte[] GetPublicKey() { }

	internal static AssemblyName[] GetReferencedAssemblies(Assembly module) { }

	public virtual AssemblyName[] GetReferencedAssemblies() { }

	internal string GetSimpleName() { }

	public virtual Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	public virtual Type GetType(string name) { }

	public virtual Type GetType(string name, bool throwOnError) { }

	internal virtual Type[] GetTypes(bool exportedOnly) { }

	public virtual Type[] GetTypes() { }

	internal Version GetVersion() { }

	internal static nint InternalGetReferencedAssemblies(Assembly module) { }

	internal RuntimeAssembly InternalGetSatelliteAssembly(string name, CultureInfo culture, Version version, bool throwOnFileNotFound, ref StackCrawlMark stackMark) { }

	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	public static Assembly Load(string assemblyString) { }

	private static Assembly load_with_partial_name(string name, Evidence e) { }

	private static Assembly LoadFrom(string assemblyFile, bool refOnly, ref StackCrawlMark stackMark) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName) { }

	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	public static bool op_Equality(Assembly left, Assembly right) { }

	public static bool op_Inequality(Assembly left, Assembly right) { }

	public static Assembly ReflectionOnlyLoad(string assemblyString) { }

	public override string ToString() { }

}

