namespace System.Text.RegularExpressions;

public delegate MatchEvaluator
{

	public MatchEvaluator(object object, nint method) { }

	public virtual string Invoke(Match match) { }

}

