namespace UnityEngine.Jobs;

public interface IJobParallelForTransform
{

	public void Execute(int index, TransformAccess transform) { }

}

