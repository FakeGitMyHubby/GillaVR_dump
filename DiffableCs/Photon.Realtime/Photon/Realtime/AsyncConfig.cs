namespace Photon.Realtime;

public class AsyncConfig
{
	public static AsyncConfig Global; //Field offset: 0x0
	private bool <CreateServiceTask>k__BackingField; //Field offset: 0x10
	private int <ServiceIntervalMs>k__BackingField; //Field offset: 0x14
	private float <OperationTimeoutSec>k__BackingField; //Field offset: 0x18
	private TaskFactory <TaskFactory>k__BackingField; //Field offset: 0x20
	private CancellationToken <CancellationToken>k__BackingField; //Field offset: 0x28

	public CancellationToken CancellationToken
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool CreateServiceTask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsCancellationRequested
	{
		 get { } //Length: 112
	}

	public float OperationTimeoutSec
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int ServiceIntervalMs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TaskFactory TaskFactory
	{
		 get { } //Length: 8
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

	public CancellationToken get_CancellationToken() { }

	public bool get_CreateServiceTask() { }

	public bool get_IsCancellationRequested() { }

	public float get_OperationTimeoutSec() { }

	public int get_ServiceIntervalMs() { }

	public TaskFactory get_TaskFactory() { }

	public TaskScheduler get_TaskScheduler() { }

	public static void InitForUnity() { }

	public void set_CancellationToken(CancellationToken value) { }

	public void set_CreateServiceTask(bool value) { }

	public void set_OperationTimeoutSec(float value) { }

	public void set_ServiceIntervalMs(int value) { }

	public void set_TaskFactory(TaskFactory value) { }

}

