namespace Photon.Realtime;

public class AsyncConfig
{
	public static AsyncConfig Global; //Field offset: 0x0
	[CompilerGenerated]
	private bool <CreateServiceTask>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <ServiceIntervalMs>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private float <OperationTimeoutSec>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TaskFactory <TaskFactory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private CancellationToken <CancellationToken>k__BackingField; //Field offset: 0x28

	public CancellationToken CancellationToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool CreateServiceTask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsCancellationRequested
	{
		 get { } //Length: 112
	}

	public float OperationTimeoutSec
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ServiceIntervalMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TaskFactory TaskFactory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TaskScheduler TaskScheduler
	{
		 get { } //Length: 156
	}

	private static AsyncConfig() { }

	public AsyncConfig() { }

	public static AsyncConfig CreateUnityAsyncConfig() { }

	public static TaskFactory CreateUnityTaskFactory() { }

	[CompilerGenerated]
	public CancellationToken get_CancellationToken() { }

	[CompilerGenerated]
	public bool get_CreateServiceTask() { }

	public bool get_IsCancellationRequested() { }

	[CompilerGenerated]
	public float get_OperationTimeoutSec() { }

	[CompilerGenerated]
	public int get_ServiceIntervalMs() { }

	[CompilerGenerated]
	public TaskFactory get_TaskFactory() { }

	public TaskScheduler get_TaskScheduler() { }

	public static void InitForUnity() { }

	[CompilerGenerated]
	public void set_CancellationToken(CancellationToken value) { }

	[CompilerGenerated]
	public void set_CreateServiceTask(bool value) { }

	[CompilerGenerated]
	public void set_OperationTimeoutSec(float value) { }

	[CompilerGenerated]
	public void set_ServiceIntervalMs(int value) { }

	[CompilerGenerated]
	public void set_TaskFactory(TaskFactory value) { }

}

