namespace System.Resources;

public sealed class ResourceReader : IElementReaderWriter<T>, T, IElementReaderWriter<T>
{
	internal class ResourceManagerMediator
	{
		private ResourceManager _rm; //Field offset: 0x10

		internal string BaseName
		{
			 get { } //Length: 28
		}

		internal string BaseNameField
		{
			 get { } //Length: 24
		}

		internal RuntimeAssembly CallingAssembly
		{
			 get { } //Length: 24
		}

		internal UltimateResourceFallbackLocation FallbackLoc
		{
			 get { } //Length: 24
		}

		internal Type LocationInfo
		{
			 get { } //Length: 24
		}

		internal bool LookedForSatelliteContractVersion
		{
			 get { } //Length: 24
			 set { } //Length: 28
		}

		internal RuntimeAssembly MainAssembly
		{
			 get { } //Length: 132
		}

		internal string ModuleDir
		{
			 get { } //Length: 24
		}

		internal CultureInfo NeutralResourcesCulture
		{
			 get { } //Length: 24
		}

		internal Version SatelliteContractVersion
		{
			 get { } //Length: 24
			 set { } //Length: 24
		}

		internal Type UserResourceSet
		{
			 get { } //Length: 24
		}

		internal ResourceManagerMediator(ResourceManager rm) { }

		internal string get_BaseName() { }

		internal string get_BaseNameField() { }

		internal RuntimeAssembly get_CallingAssembly() { }

		internal UltimateResourceFallbackLocation get_FallbackLoc() { }

		internal Type get_LocationInfo() { }

		internal bool get_LookedForSatelliteContractVersion() { }

		internal RuntimeAssembly get_MainAssembly() { }

		internal string get_ModuleDir() { }

		internal CultureInfo get_NeutralResourcesCulture() { }

		internal Version get_SatelliteContractVersion() { }

		internal Type get_UserResourceSet() { }

		internal string GetResourceFileName(CultureInfo culture) { }

		internal Version ObtainSatelliteContractVersion(Assembly a) { }

		internal void set_LookedForSatelliteContractVersion(bool value) { }

		internal void set_SatelliteContractVersion(Version value) { }

	}

	private BinaryReader _store; //Field offset: 0x10
	internal Dictionary<string, ResourceLocator> _resCache; //Field offset: 0x18
	private long _nameSectionOffset; //Field offset: 0x20
	private long _dataSectionOffset; //Field offset: 0x28
	private int[] _nameHashes; //Field offset: 0x30
	private int* _nameHashesPtr; //Field offset: 0x38
	private int[] _namePositions; //Field offset: 0x40
	private int* _namePositionsPtr; //Field offset: 0x48
	private RuntimeType[] _typeTable; //Field offset: 0x50
	private int[] _typeNamePositions; //Field offset: 0x58
	private BinaryFormatter _objFormatter; //Field offset: 0x60
	private int _numResources; //Field offset: 0x68
	private UnmanagedMemoryStream _ums; //Field offset: 0x70
	private int _version; //Field offset: 0x78

	private object _LoadObjectV1(int pos) { }

	private object _LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	private void _ReadResources() { }

	internal ResourceReader(Stream stream, Dictionary<string, ResourceLocator> resCache) { }

	private string AllocateStringForNameIndex(int index, out int dataOffset) { }

	public void Close() { }

	private bool CompareStringEqualsName(string name) { }

	private object DeserializeObject(int typeIndex) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	internal int FindPosForResource(string name) { }

	private RuntimeType FindType(int typeIndex) { }

	public IDictionaryEnumerator GetEnumerator() { }

	internal ResourceEnumerator GetEnumeratorInternal() { }

	private int GetNameHash(int index) { }

	private int GetNamePosition(int index) { }

	private object GetValueForNameIndex(int index) { }

	internal object LoadObject(int pos, out ResourceTypeCode typeCode) { }

	internal object LoadObject(int pos) { }

	internal object LoadObjectV1(int pos) { }

	internal object LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	internal string LoadString(int pos) { }

	private void ReadResources() { }

	internal static int ReadUnalignedI4(int* p) { }

	private void SkipString() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

