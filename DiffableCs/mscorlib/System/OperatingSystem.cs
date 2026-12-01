namespace System;

public sealed class OperatingSystem : T, IComparable<FixedList64Bytes<T>>
{
	private readonly Version _version; //Field offset: 0x10
	private readonly PlatformID _platform; //Field offset: 0x18
	private readonly string _servicePack; //Field offset: 0x20
	private string _versionString; //Field offset: 0x28

	public PlatformID Platform
	{
		 get { } //Length: 8
	}

	public Version Version
	{
		 get { } //Length: 8
	}

	public string VersionString
	{
		 get { } //Length: 528
	}

	public OperatingSystem(PlatformID platform, Version version) { }

	internal OperatingSystem(PlatformID platform, Version version, string servicePack) { }

	public object Clone() { }

	public PlatformID get_Platform() { }

	public Version get_Version() { }

	public string get_VersionString() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

