namespace Liv.Lck;

public static class LckMediator
{
	private static readonly Dictionary<string, ILckCamera> _cameras; //Field offset: 0x0
	private static readonly Dictionary<string, ILckMonitor> _monitors; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<ILckCamera> CameraRegistered; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<ILckCamera> CameraUnregistered; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<ILckMonitor> MonitorRegistered; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<ILckMonitor> MonitorUnregistered; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<string, string> MonitorToCameraAssignment; //Field offset: 0x30

	public static event Action<ILckCamera> CameraRegistered
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<ILckCamera> CameraUnregistered
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<ILckMonitor> MonitorRegistered
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<string, string> MonitorToCameraAssignment
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<ILckMonitor> MonitorUnregistered
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	private static LckMediator() { }

	[CompilerGenerated]
	public static void add_CameraRegistered(Action<ILckCamera> value) { }

	[CompilerGenerated]
	public static void add_CameraUnregistered(Action<ILckCamera> value) { }

	[CompilerGenerated]
	public static void add_MonitorRegistered(Action<ILckMonitor> value) { }

	[CompilerGenerated]
	public static void add_MonitorToCameraAssignment(Action<string, string> value) { }

	[CompilerGenerated]
	public static void add_MonitorUnregistered(Action<ILckMonitor> value) { }

	public static ILckCamera GetCameraById(string id) { }

	public static IEnumerable<ILckCamera> GetCameras() { }

	public static ILckMonitor GetMonitorById(string id) { }

	public static IEnumerable<ILckMonitor> GetMonitors() { }

	public static void NotifyMixerAboutMonitorForCamera(string monitorId, string cameraId) { }

	public static void RegisterCamera(ILckCamera camera) { }

	public static void RegisterMonitor(ILckMonitor monitor) { }

	[CompilerGenerated]
	public static void remove_CameraRegistered(Action<ILckCamera> value) { }

	[CompilerGenerated]
	public static void remove_CameraUnregistered(Action<ILckCamera> value) { }

	[CompilerGenerated]
	public static void remove_MonitorRegistered(Action<ILckMonitor> value) { }

	[CompilerGenerated]
	public static void remove_MonitorToCameraAssignment(Action<string, string> value) { }

	[CompilerGenerated]
	public static void remove_MonitorUnregistered(Action<ILckMonitor> value) { }

	public static void UnregisterCamera(ILckCamera camera) { }

	public static void UnregisterMonitor(ILckMonitor monitor) { }

}

