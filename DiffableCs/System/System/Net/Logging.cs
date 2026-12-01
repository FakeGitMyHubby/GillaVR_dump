namespace System.Net;

internal static class Logging
{

	internal static TraceSource HttpListener
	{
		 get { } //Length: 8
	}

	internal static bool On
	{
		 get { } //Length: 8
	}

	internal static TraceSource Sockets
	{
		 get { } //Length: 8
	}

	internal static TraceSource Web
	{
		 get { } //Length: 8
	}

	internal static void Enter(TraceSource traceSource, object obj, string method, object paramObject) { }

	internal static void Enter(TraceSource traceSource, string msg) { }

	internal static void Enter(TraceSource traceSource, string msg, string parameters) { }

	internal static void Exception(TraceSource traceSource, object obj, string method, Exception e) { }

	internal static void Exit(TraceSource traceSource, object obj, string method, object retObject) { }

	internal static void Exit(TraceSource traceSource, string msg, string parameters) { }

	internal static void Exit(TraceSource traceSource, string msg) { }

	internal static TraceSource get_HttpListener() { }

	internal static bool get_On() { }

	internal static TraceSource get_Sockets() { }

	internal static TraceSource get_Web() { }

	internal static void PrintError(TraceSource traceSource, string msg) { }

	internal static void PrintInfo(TraceSource traceSource, object obj, string method, string msg) { }

	internal static void PrintInfo(TraceSource traceSource, object obj, string msg) { }

	internal static void PrintInfo(TraceSource traceSource, string msg) { }

	internal static void PrintWarning(TraceSource traceSource, object obj, string method, string msg) { }

	internal static void PrintWarning(TraceSource traceSource, string msg) { }

}

