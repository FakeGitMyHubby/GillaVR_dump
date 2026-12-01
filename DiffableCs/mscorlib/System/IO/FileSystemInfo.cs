namespace System.IO;

public abstract class FileSystemInfo : MarshalByRefObject, IEnumerable<NetworkObject>
{
	private FileStatus _fileStatus; //Field offset: 0x18
	protected string FullPath; //Field offset: 0x90
	protected string OriginalPath; //Field offset: 0x98
	internal string _name; //Field offset: 0xA0

	public FileAttributes Attributes
	{
		 get { } //Length: 204
	}

	public virtual bool Exists
	{
		 get { } //Length: 136
	}

	internal bool ExistsCore
	{
		 get { } //Length: 152
	}

	public virtual string FullName
	{
		 get { } //Length: 8
	}

	internal long LengthCore
	{
		 get { } //Length: 116
	}

	public virtual string Name
	{
		 get { } //Length: 8
	}

	internal string NormalizedPath
	{
		 get { } //Length: 8
	}

	protected FileSystemInfo() { }

	protected FileSystemInfo(SerializationInfo info, StreamingContext context) { }

	public FileAttributes get_Attributes() { }

	public virtual bool get_Exists() { }

	internal bool get_ExistsCore() { }

	public virtual string get_FullName() { }

	internal long get_LengthCore() { }

	public virtual string get_Name() { }

	internal string get_NormalizedPath() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

