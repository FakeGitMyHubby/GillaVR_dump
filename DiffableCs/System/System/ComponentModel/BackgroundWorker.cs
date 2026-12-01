namespace System.ComponentModel;

public class BackgroundWorker : Component
{
	private bool _canCancelWorker; //Field offset: 0x28
	private bool _workerReportsProgress; //Field offset: 0x29
	private bool _cancellationPending; //Field offset: 0x2A
	private bool _isRunning; //Field offset: 0x2B
	private AsyncOperation _asyncOperation; //Field offset: 0x30
	private readonly SendOrPostCallback _operationCompleted; //Field offset: 0x38
	private readonly SendOrPostCallback _progressReporter; //Field offset: 0x40
	private DoWorkEventHandler DoWork; //Field offset: 0x48
	private ProgressChangedEventHandler ProgressChanged; //Field offset: 0x50
	private RunWorkerCompletedEventHandler RunWorkerCompleted; //Field offset: 0x58

	public event DoWorkEventHandler DoWork
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event ProgressChangedEventHandler ProgressChanged
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event RunWorkerCompletedEventHandler RunWorkerCompleted
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public bool CancellationPending
	{
		 get { } //Length: 8
	}

	public bool IsBusy
	{
		 get { } //Length: 8
	}

	public bool WorkerReportsProgress
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool WorkerSupportsCancellation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BackgroundWorker() { }

	private void <RunWorkerAsync>b__27_0(object arg) { }

	public void add_DoWork(DoWorkEventHandler value) { }

	public void add_ProgressChanged(ProgressChangedEventHandler value) { }

	public void add_RunWorkerCompleted(RunWorkerCompletedEventHandler value) { }

	private void AsyncOperationCompleted(object arg) { }

	public void CancelAsync() { }

	protected override void Dispose(bool disposing) { }

	public bool get_CancellationPending() { }

	public bool get_IsBusy() { }

	public bool get_WorkerReportsProgress() { }

	public bool get_WorkerSupportsCancellation() { }

	protected virtual void OnDoWork(DoWorkEventArgs e) { }

	protected virtual void OnProgressChanged(ProgressChangedEventArgs e) { }

	protected virtual void OnRunWorkerCompleted(RunWorkerCompletedEventArgs e) { }

	private void ProgressReporter(object arg) { }

	public void remove_DoWork(DoWorkEventHandler value) { }

	public void remove_ProgressChanged(ProgressChangedEventHandler value) { }

	public void remove_RunWorkerCompleted(RunWorkerCompletedEventHandler value) { }

	public void ReportProgress(int percentProgress, object userState) { }

	public void ReportProgress(int percentProgress) { }

	public void RunWorkerAsync(object argument) { }

	public void RunWorkerAsync() { }

	public void set_WorkerReportsProgress(bool value) { }

	public void set_WorkerSupportsCancellation(bool value) { }

	private void WorkerThreadStart(object argument) { }

}

