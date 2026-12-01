namespace System.Net;

internal static class UnsafeNclNativeMethods
{
	internal enum Enum : int
	{
		HttpHeaderCacheControl = null,
		HttpHeaderConnection = null,
		HttpHeaderDate = null,
		HttpHeaderKeepAlive = null,
		HttpHeaderPragma = null,
		HttpHeaderTrailer = null,
		HttpHeaderTransferEncoding = null,
		HttpHeaderUpgrade = null,
		HttpHeaderVia = null,
		HttpHeaderWarning = null,
		HttpHeaderAllow = null,
		HttpHeaderContentLength = null,
		HttpHeaderContentType = null,
		HttpHeaderContentEncoding = null,
		HttpHeaderContentLanguage = null,
		HttpHeaderContentLocation = null,
		HttpHeaderContentMd5 = null,
		HttpHeaderContentRange = null,
		HttpHeaderExpires = null,
		HttpHeaderLastModified = null,
		HttpHeaderAcceptRanges = null,
		HttpHeaderAge = null,
		HttpHeaderEtag = null,
		HttpHeaderLocation = null,
		HttpHeaderProxyAuthenticate = null,
		HttpHeaderRetryAfter = null,
		HttpHeaderServer = null,
		HttpHeaderSetCookie = null,
		HttpHeaderVary = null,
		HttpHeaderWwwAuthenticate = null,
		HttpHeaderResponseMaximum = null,
		HttpHeaderMaximum = null,
	}

	internal static class HttpApi
	{
		internal static class HTTP_REQUEST_HEADER_ID
		{
			private static string[] m_Strings; //Field offset: 0x0

			private static HTTP_REQUEST_HEADER_ID() { }

			internal static string ToString(int position) { }

		}

		internal static class HTTP_RESPONSE_HEADER_ID
		{
			private static Hashtable m_Hashtable; //Field offset: 0x0

			private static HTTP_RESPONSE_HEADER_ID() { }

			internal static int IndexOfKnownHeader(string HeaderName) { }

			internal static string ToString(int position) { }

		}

		private class PathListComparer : IEquatable<T>
		{
			internal static readonly PathListComparer StaticInstance; //Field offset: 0x0

			private static PathListComparer() { }

			public PathListComparer() { }

			private int System.Collections.IComparer.Compare(object ol, object or) { }

		}

		private const int HttpHeaderRequestMaximum = null; //Field offset: 0x0
		private const int HttpHeaderResponseMaximum = null; //Field offset: 0x0
		private static string[] m_Strings; //Field offset: 0x0

		private static HttpApi() { }

	}


}

