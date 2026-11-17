//Type is in global namespace

internal static class Interop
{
	internal enum Error : int
	{
		SUCCESS = null,
		E2BIG = null,
		EACCES = null,
		EADDRINUSE = null,
		EADDRNOTAVAIL = null,
		EAFNOSUPPORT = null,
		EAGAIN = null,
		EALREADY = null,
		EBADF = null,
		EBADMSG = null,
		EBUSY = null,
		ECANCELED = null,
		ECHILD = null,
		ECONNABORTED = null,
		ECONNREFUSED = null,
		ECONNRESET = null,
		EDEADLK = null,
		EDESTADDRREQ = null,
		EDOM = null,
		EDQUOT = null,
		EEXIST = null,
		EFAULT = null,
		EFBIG = null,
		EHOSTUNREACH = null,
		EIDRM = null,
		EILSEQ = null,
		EINPROGRESS = null,
		EINTR = null,
		EINVAL = null,
		EIO = null,
		EISCONN = null,
		EISDIR = null,
		ELOOP = null,
		EMFILE = null,
		EMLINK = null,
		EMSGSIZE = null,
		EMULTIHOP = null,
		ENAMETOOLONG = null,
		ENETDOWN = null,
		ENETRESET = null,
		ENETUNREACH = null,
		ENFILE = null,
		ENOBUFS = null,
		ENODEV = null,
		ENOENT = null,
		ENOEXEC = null,
		ENOLCK = null,
		ENOLINK = null,
		ENOMEM = null,
		ENOMSG = null,
		ENOPROTOOPT = null,
		ENOSPC = null,
		ENOSYS = null,
		ENOTCONN = null,
		ENOTDIR = null,
		ENOTEMPTY = null,
		ENOTSOCK = null,
		ENOTSUP = null,
		ENOTTY = null,
		ENXIO = null,
		EOVERFLOW = null,
		EPERM = null,
		EPIPE = null,
		EPROTO = null,
		EPROTONOSUPPORT = null,
		EPROTOTYPE = null,
		ERANGE = null,
		EROFS = null,
		ESPIPE = null,
		ESRCH = null,
		ESTALE = null,
		ETIMEDOUT = null,
		ETXTBSY = null,
		EXDEV = null,
		ESOCKTNOSUPPORT = null,
		EPFNOSUPPORT = null,
		ESHUTDOWN = null,
		EHOSTDOWN = null,
		ENODATA = null,
		EOPNOTSUPP = null,
		EWOULDBLOCK = null,
	}

	internal struct ErrorInfo
	{
		private Error _error; //Field offset: 0x0
		private int _rawErrno; //Field offset: 0x4

		internal Error Error
		{
			 get { } //Length: 8
		}

		internal int RawErrno
		{
			 get { } //Length: 108
		}

		internal ErrorInfo(int errno) { }

		internal ErrorInfo(Error error) { }

		internal Error get_Error() { }

		internal int get_RawErrno() { }

		internal string GetErrorMessage() { }

		public override string ToString() { }

	}

	[Flags]
	internal enum Permissions : int
	{
		Mask = null,
		S_IRWXU = null,
		S_IRUSR = null,
		S_IWUSR = null,
		S_IXUSR = null,
		S_IRWXG = null,
		S_IRGRP = null,
		S_IWGRP = null,
		S_IXGRP = null,
		S_IRWXO = null,
		S_IROTH = null,
		S_IWOTH = null,
		S_IXOTH = null,
	}


	internal static long CheckIo(long result, string path = null, bool isDirectory = null, Func<ErrorInfo, ErrorInfo> errorRewriter = null) { }

	internal static int CheckIo(int result, string path = null, bool isDirectory = null, Func<ErrorInfo, ErrorInfo> errorRewriter = null) { }

	internal static Exception GetExceptionForIoErrno(ErrorInfo errorInfo, string path = null, bool isDirectory = null) { }

	internal static Exception GetIOException(ErrorInfo errorInfo) { }

	internal static void GetRandomBytes(byte* buffer, int length) { }

	private static void ThrowExceptionForIoErrno(ErrorInfo errorInfo, string path, bool isDirectory, Func<ErrorInfo, ErrorInfo> errorRewriter) { }

}

