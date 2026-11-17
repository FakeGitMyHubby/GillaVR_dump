namespace Mono;

internal static class RuntimeStructs
{
	internal struct GenericParamInfo
	{
		internal MonoClass* pklass; //Field offset: 0x0
		internal nint name; //Field offset: 0x8
		internal ushort flags; //Field offset: 0x10
		internal uint token; //Field offset: 0x14
		internal MonoClass** constraints; //Field offset: 0x18

	}

	internal struct MonoClass
	{

	}

	internal struct RemoteClass
	{
		internal nint default_vtable; //Field offset: 0x0
		internal nint xdomain_vtable; //Field offset: 0x8
		internal MonoClass* proxy_class; //Field offset: 0x10
		internal nint proxy_class_name; //Field offset: 0x18
		internal uint interface_count; //Field offset: 0x20

	}

	internal static class Sys
	{
		internal struct DirectoryEntry
		{
			internal byte* Name; //Field offset: 0x0
			internal int NameLength; //Field offset: 0x8
			internal NodeType InodeType; //Field offset: 0xC

			internal ReadOnlySpan<char> GetName(Span<char> buffer) { }

		}

		internal struct FileStatus
		{
			internal FileStatusFlags Flags; //Field offset: 0x0
			internal int Mode; //Field offset: 0x4
			internal uint Uid; //Field offset: 0x8
			internal uint Gid; //Field offset: 0xC
			internal long Size; //Field offset: 0x10
			internal long ATime; //Field offset: 0x18
			internal long ATimeNsec; //Field offset: 0x20
			internal long MTime; //Field offset: 0x28
			internal long MTimeNsec; //Field offset: 0x30
			internal long CTime; //Field offset: 0x38
			internal long CTimeNsec; //Field offset: 0x40
			internal long BirthTime; //Field offset: 0x48
			internal long BirthTimeNsec; //Field offset: 0x50
			internal long Dev; //Field offset: 0x58
			internal long Ino; //Field offset: 0x60
			internal uint UserFlags; //Field offset: 0x68

		}

		[Flags]
		internal enum FileStatusFlags : int
		{
			None = null,
			HasBirthTime = null,
		}

		internal enum NodeType : int
		{
			DT_UNKNOWN = null,
			DT_FIFO = null,
			DT_CHR = null,
			DT_DIR = null,
			DT_BLK = null,
			DT_REG = null,
			DT_LNK = null,
			DT_SOCK = null,
			DT_WHT = null,
		}

		internal struct RuntimeEventHandle
		{
			private nint value; //Field offset: 0x0

			public nint Value
			{
				 get { } //Length: 8
			}

			internal RuntimeEventHandle(nint v) { }

			public override bool Equals(object obj) { }

			public nint get_Value() { }

			public override int GetHashCode() { }

		}

		internal static readonly bool CanSetHiddenFlag; //Field offset: 0x0

		private static Sys() { }

		internal static int CloseDir(nint dir) { }

		internal static int ConvertErrorPalToPlatform(Error error) { }

		internal static Error ConvertErrorPlatformToPal(int platformErrno) { }

		internal static int CopyFile(SafeFileHandle source, SafeFileHandle destination) { }

		internal static int DoubleToString(double value, byte* format, byte* buffer, int bufferLength) { }

		internal static uint GetEGid() { }

		internal static uint GetEUid() { }

		internal static ErrorInfo GetLastErrorInfo() { }

		internal static void GetNonCryptographicallySecureRandomBytes(byte* buffer, int length) { }

		internal static int GetReadDirRBufferSize() { }

		private static int LChflagsCanSetHiddenFlag() { }

		internal static int LStat(ReadOnlySpan<char> path, out FileStatus output) { }

		internal static int LStat(ref byte path, out FileStatus output) { }

		internal static int LStat(string path, out FileStatus output) { }

		internal static int MkDir(string path, int mode) { }

		internal static nint OpenDir(string path) { }

		internal static int ReadDirR(nint dir, byte* buffer, int bufferSize, out DirectoryEntry outputEntry) { }

		public static string ReadLink(string path) { }

		private static int ReadLink(string path, byte[] buffer, int bufferSize) { }

		internal static int Stat(string path, out FileStatus output) { }

		internal static int Stat(ref byte path, out FileStatus output) { }

		internal static int Stat(ReadOnlySpan<char> path, out FileStatus output) { }

		internal static string StrError(int platformErrno) { }

		private static byte* StrErrorR(int platformErrno, byte* buffer, int bufferSize) { }

		internal static int Symlink(string target, string linkPath) { }

		internal static int Unlink(string pathname) { }

	}


}

