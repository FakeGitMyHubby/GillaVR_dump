namespace Fusion;

public interface IAfterHostMigration : Action<ILckMonitor>
{

	public void AfterHostMigration() { }

}

