namespace System.Resources;

[ComVisible(True)]
public class ResourceManager
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__5 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private CultureInfo <>2__current; //Field offset: 0x18
		public ResourceFallbackManager <>4__this; //Field offset: 0x20
		private bool <reachedNeutralResourcesCulture>5__2; //Field offset: 0x28
		private CultureInfo <currentCulture>5__3; //Field offset: 0x30

		private CultureInfo System.Collections.Generic.IEnumerator<System.Globalization.CultureInfo>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__5(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private CultureInfo System.Collections.Generic.IEnumerator<System.Globalization.CultureInfo>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal class CultureNameResourceSetPair
	{
		public string lastCultureName; //Field offset: 0x10
		public ResourceSet lastResourceSet; //Field offset: 0x18

		public CultureNameResourceSetPair() { }

	}

	public static readonly int MagicNumber; //Field offset: 0x0
	public static readonly int HeaderVersionNumber; //Field offset: 0x4
	private static readonly Type _minResourceSet; //Field offset: 0x8
	internal static readonly string ResReaderTypeName; //Field offset: 0x10
	internal static readonly string ResSetTypeName; //Field offset: 0x18
	internal static readonly string MscorlibName; //Field offset: 0x20
	internal static readonly int DEBUG; //Field offset: 0x28
	protected string BaseNameField; //Field offset: 0x10
	[Obsolete("call InternalGetResourceSet instead")]
	protected Hashtable ResourceSets; //Field offset: 0x18
	private Dictionary<string, ResourceSet> _resourceSets; //Field offset: 0x20
	private string moduleDir; //Field offset: 0x28
	protected Assembly MainAssembly; //Field offset: 0x30
	private Type _locationInfo; //Field offset: 0x38
	private Type _userResourceSet; //Field offset: 0x40
	private CultureInfo _neutralResourcesCulture; //Field offset: 0x48
	private CultureNameResourceSetPair _lastUsedResourceCache; //Field offset: 0x50
	private bool _ignoreCase; //Field offset: 0x58
	private bool UseManifest; //Field offset: 0x59
	[OptionalField(VersionAdded = 1)]
	private bool UseSatelliteAssem; //Field offset: 0x5A
	[OptionalField]
	private UltimateResourceFallbackLocation _fallbackLoc; //Field offset: 0x5C
	[OptionalField]
	private Version _satelliteContractVersion; //Field offset: 0x60
	[OptionalField]
	private bool _lookedForSatelliteContractVersion; //Field offset: 0x68
	[OptionalField(VersionAdded = 1)]
	private Assembly _callingAssembly; //Field offset: 0x70
	[OptionalField(VersionAdded = 4)]
	private RuntimeAssembly m_callingAssembly; //Field offset: 0x78
	private IResourceGroveler resourceGroveler; //Field offset: 0x80

	public virtual string BaseName
	{
		 get { } //Length: 8
	}

	protected UltimateResourceFallbackLocation FallbackLocation
	{
		 get { } //Length: 8
	}

	public virtual bool IgnoreCase
	{
		 get { } //Length: 8
	}

	private static ResourceManager() { }

	protected ResourceManager() { }

	public ResourceManager(string baseName, Assembly assembly) { }

	public ResourceManager(Type resourceSource) { }

	private static void AddResourceSet(Dictionary<string, ResourceSet> localResourceSets, string cultureName, ref ResourceSet rs) { }

	private void CommonAssemblyInit() { }

	internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2) { }

	public virtual string get_BaseName() { }

	protected UltimateResourceFallbackLocation get_FallbackLocation() { }

	public virtual bool get_IgnoreCase() { }

	internal ResourceSet GetFirstResourceSet(CultureInfo culture) { }

	protected static CultureInfo GetNeutralResourcesLanguage(Assembly a) { }

	protected virtual string GetResourceFileName(CultureInfo culture) { }

	public virtual ResourceSet GetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents) { }

	protected static Version GetSatelliteContractVersion(Assembly a) { }

	public virtual string GetString(string name, CultureInfo culture) { }

	private void Init() { }

	protected virtual ResourceSet InternalGetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents) { }

	private ResourceSet InternalGetResourceSet(CultureInfo requestedCulture, bool createIfNotExists, bool tryParents, ref StackCrawlMark stackMark) { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx) { }

	private void SetAppXConfiguration() { }

}

