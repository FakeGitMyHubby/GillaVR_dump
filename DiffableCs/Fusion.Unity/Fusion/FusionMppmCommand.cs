namespace Fusion;

public abstract class FusionMppmCommand
{

	public virtual bool NeedsAck
	{
		 get { } //Length: 8
	}

	public virtual string PersistentKey
	{
		 get { } //Length: 8
	}

	protected FusionMppmCommand() { }

	public virtual void Execute() { }

	public virtual Task ExecuteAsync() { }

	public virtual bool get_NeedsAck() { }

	public virtual string get_PersistentKey() { }

}

