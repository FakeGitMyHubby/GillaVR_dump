namespace System.Diagnostics;

[ComVisible(True)]
[MonoTODO("Serialized objects are not compatible with MS.NET")]
public class StackFrame
{
	public const int OFFSET_UNKNOWN = null; //Field offset: 0x0
	private int ilOffset; //Field offset: 0x10
	private int nativeOffset; //Field offset: 0x14
	private long methodAddress; //Field offset: 0x18
	private uint methodIndex; //Field offset: 0x20
	private MethodBase methodBase; //Field offset: 0x28
	private string fileName; //Field offset: 0x30
	private int lineNumber; //Field offset: 0x38
	private int columnNumber; //Field offset: 0x3C
	private string internalMethodName; //Field offset: 0x40

	public StackFrame() { }

	public StackFrame(int skipFrames, bool fNeedFileInfo) { }

	private static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column) { }

	public virtual int GetFileLineNumber() { }

	public virtual string GetFileName() { }

	public virtual int GetILOffset() { }

	internal string GetInternalMethodName() { }

	public virtual MethodBase GetMethod() { }

	internal long GetMethodAddress() { }

	internal uint GetMethodIndex() { }

	public virtual int GetNativeOffset() { }

	internal string GetSecureFileName() { }

	public override string ToString() { }

}

