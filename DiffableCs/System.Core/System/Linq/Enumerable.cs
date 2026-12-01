namespace System.Linq;

public static class Enumerable
{
	private sealed class <>c__DisplayClass6_0`1
	{
		public Func<TSource, bool> predicate1; //Field offset: 0x0
		public Func<TSource, bool> predicate2; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal bool <CombinePredicates>b__0(TSource x) { }

	}

	private sealed class <>c__DisplayClass7_0`3
	{
		public Func<TSource, TSource> selector2; //Field offset: 0x0
		public Func<TResult, TSource> selector1; //Field offset: 0x0

		public <>c__DisplayClass7_0`3() { }

		internal TSource <CombineSelectors>b__0(TResult x) { }

	}

	private sealed class <CastIterator>d__99`1 : List<NetworkId>, T, List<OTL_FeatureTag>, T, List<OTL_FeatureTag>
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable source; //Field offset: 0x0
		public IEnumerable <>3__source; //Field offset: 0x0
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TResult>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 48
		}

		public <CastIterator>d__99`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <ConcatIterator>d__59`1 : List<Mesh>, T, List<Mesh>, T, List<Mesh>
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <ConcatIterator>d__59`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <DistinctIterator>d__68`1 : T, List<Mesh>, T, List<MeshFilter>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 36
		}

		public <DistinctIterator>d__68`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <ExceptIterator>d__77`1 : T, List<ModifierSpec>, T, List<MonsterBrain>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public <ExceptIterator>d__77`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <OfTypeIterator>d__97`1 : T, List<NetworkBehaviour>, T, List<NetworkId>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable source; //Field offset: 0x0
		public IEnumerable <>3__source; //Field offset: 0x0
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TResult>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <OfTypeIterator>d__97`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <RangeIterator>d__115 : T, List<object>, T, List<object>, T
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private int start; //Field offset: 0x1C
		public int <>3__start; //Field offset: 0x20
		private int count; //Field offset: 0x24
		public int <>3__count; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x2C

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public <RangeIterator>d__115(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <ReverseIterator>d__79`1 : List<MonsterClimb>, T, List<MonsterNet>, T, List<NameAndParameters>
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Buffer<TSource> <buffer>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 36
		}

		public <ReverseIterator>d__79`1(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <SelectIterator>d__5`2 : List<Material>, T, List<MaterialPropertyBlock>, T, List<MaterialPropertyBlock>
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, int, TResult> selector; //Field offset: 0x0
		public Func<TSource, int, TResult> <>3__selector; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SelectIterator>d__5`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <SelectManyIterator>d__17`2 : T, List<MaterialPropertyBlock>, T, List<MaterialPropertyValue>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TMiddle> source; //Field offset: 0x0
		public IEnumerable<TMiddle> <>3__source; //Field offset: 0x0
		private Func<TMiddle, IEnumerable<TResult>> selector; //Field offset: 0x0
		public Func<TMiddle, IEnumerable<TResult>> <>3__selector; //Field offset: 0x0
		private IEnumerator<TMiddle> <>7__wrap1; //Field offset: 0x0
		private IEnumerator<TResult> <>7__wrap2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 36
		}

		public <SelectManyIterator>d__17`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <SkipIterator>d__31`1 : T, List<MembershipModel>, T, List<MembershipModel>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TResult> source; //Field offset: 0x0
		public IEnumerable<TResult> <>3__source; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private IEnumerator<TResult> <e>5__2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SkipIterator>d__31`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TResult System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <TakeIterator>d__25`1 : List<Matrix4x4>, T, List<Member>, T, List<MemberInfo>
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 48
		}

		public <TakeIterator>d__25`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <UnionIterator>d__71`1 : List<MeshGenerationNodeImpl>, T, List<MeshHandle>, T, List<Message>
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public <UnionIterator>d__71`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private abstract class Iterator`1 : T, List<MatchmakingQueueTeam>, T, List<Material>, T
	{
		private int threadId; //Field offset: 0x0
		internal int state; //Field offset: 0x0
		internal TSource current; //Field offset: 0x0

		public TSource Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 48
		}

		public Iterator`1() { }

		public abstract Iterator<TSource> Clone() { }

		public virtual void Dispose() { }

		public TSource get_Current() { }

		public IEnumerator<TSource> GetEnumerator() { }

		public abstract bool MoveNext() { }

		public abstract IEnumerable<TSource> Select(Func<TSource, TSource> selector) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		public abstract IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereArrayIterator`1
	{
		private TSource[] source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private int index; //Field offset: 0x0

		public WhereArrayIterator`1(TSource[] source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereEnumerableIterator`1
	{
		private IEnumerable<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		public WhereEnumerableIterator`1(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override void Dispose() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereListIterator`1
	{
		private List<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Enumerator<TSource> enumerator; //Field offset: 0x0

		public WhereListIterator`1(List<TSource> source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereSelectArrayIterator`2
	{
		private TResult[] source; //Field offset: 0x0
		private Func<TResult, bool> predicate; //Field offset: 0x0
		private Func<TResult, TResult2> selector; //Field offset: 0x0
		private int index; //Field offset: 0x0

		public WhereSelectArrayIterator`2(TResult[] source, Func<TResult, bool> predicate, Func<TResult, TResult2> selector) { }

		public override Iterator<TResult2> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TSource> Select(Func<TResult2, TSource> selector) { }

		public override IEnumerable<TResult2> Where(Func<TResult2, bool> predicate) { }

	}

	private class WhereSelectEnumerableIterator`2
	{
		private IEnumerable<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Func<TSource, TResult2> selector; //Field offset: 0x0
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		public WhereSelectEnumerableIterator`2(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult2> selector) { }

		public override Iterator<TResult2> Clone() { }

		public override void Dispose() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TResult2, TResult> selector) { }

		public override IEnumerable<TResult2> Where(Func<TResult2, bool> predicate) { }

	}

	private class WhereSelectListIterator`2
	{
		private List<TResult> source; //Field offset: 0x0
		private Func<TResult, bool> predicate; //Field offset: 0x0
		private Func<TResult, TResult2> selector; //Field offset: 0x0
		private Enumerator<TResult> enumerator; //Field offset: 0x0

		public WhereSelectListIterator`2(List<TResult> source, Func<TResult, bool> predicate, Func<TResult, TResult2> selector) { }

		public override Iterator<TResult2> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TSource> Select(Func<TResult2, TSource> selector) { }

		public override IEnumerable<TResult2> Where(Func<TResult2, bool> predicate) { }

	}


	public static bool All(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static bool Any(IEnumerable<TResult> source, Func<TResult, bool> predicate) { }

	public static bool Any(IEnumerable<TResult> source) { }

	public static IEnumerable<TSource> AsEnumerable(IEnumerable<TSource> source) { }

	public static IEnumerable<TResult> Cast(IEnumerable source) { }

	private static IEnumerable<TResult> CastIterator(IEnumerable source) { }

	private static Func<TSource, bool> CombinePredicates(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2) { }

	private static Func<TResult, TSource> CombineSelectors(Func<TResult, TSource> selector1, Func<TSource, TSource> selector2) { }

	public static IEnumerable<TSource> Concat(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	private static IEnumerable<TKey> ConcatIterator(IEnumerable<TKey> first, IEnumerable<TKey> second) { }

	public static bool Contains(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }

	public static bool Contains(IEnumerable<TSource> source, TSource value) { }

	public static int Count(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static int Count(IEnumerable<TSource> source) { }

	public static IEnumerable<TSource> Distinct(IEnumerable<TSource> source) { }

	private static IEnumerable<TSource> DistinctIterator(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }

	public static TSource ElementAt(IEnumerable<TSource> source, int index) { }

	public static IEnumerable<TResult> Empty() { }

	public static IEnumerable<TSource> Except(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	private static IEnumerable<TSource> ExceptIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	public static TResult First(IEnumerable<TResult> source) { }

	public static TResult First(IEnumerable<TResult> source, Func<TResult, bool> predicate) { }

	public static TSource FirstOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static TSource FirstOrDefault(IEnumerable<TSource> source) { }

	public static IEnumerable<IGrouping<TKey, TSource>> GroupBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	public static TSource Last(IEnumerable<TSource> source) { }

	public static TSource LastOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static TSource LastOrDefault(IEnumerable<TSource> source) { }

	public static int Max(IEnumerable<TSource> source, Func<TSource, int> selector) { }

	public static int Max(IEnumerable<int> source) { }

	public static TSource Max(IEnumerable<TSource> source) { }

	public static int Min(IEnumerable<int> source) { }

	public static IEnumerable<TKey> OfType(IEnumerable source) { }

	private static IEnumerable<TElement> OfTypeIterator(IEnumerable source) { }

	public static IOrderedEnumerable<TSource> OrderBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	public static IOrderedEnumerable<TSource> OrderBy(IEnumerable<TSource> source, Func<TSource, TSource> keySelector) { }

	public static IOrderedEnumerable<TSource> OrderByDescending(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	public static IEnumerable<int> Range(int start, int count) { }

	private static IEnumerable<int> RangeIterator(int start, int count) { }

	public static IEnumerable<TSource> Repeat(TSource element, int count) { }

	private static IEnumerable<TSource> RepeatIterator(TSource element, int count) { }

	public static IEnumerable<TSource> Reverse(IEnumerable<TSource> source) { }

	private static IEnumerable<TSource> ReverseIterator(IEnumerable<TSource> source) { }

	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }

	public static IEnumerable<TSource> Select(IEnumerable<TResult> source, Func<TResult, TSource> selector) { }

	private static IEnumerable<TResult> SelectIterator(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }

	public static IEnumerable<TResult> SelectMany(IEnumerable<TMiddle> source, Func<TMiddle, IEnumerable<TResult>> selector) { }

	private static IEnumerable<TResult> SelectManyIterator(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }

	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	public static TSource Single(IEnumerable<TSource> source) { }

	public static TSource Single(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static TSource SingleOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	public static TSource SingleOrDefault(IEnumerable<TSource> source) { }

	public static IEnumerable<TSource> Skip(IEnumerable<TSource> source, int count) { }

	private static IEnumerable<TSource> SkipIterator(IEnumerable<TSource> source, int count) { }

	public static int Sum(IEnumerable<int> source) { }

	public static float Sum(IEnumerable<TSource> source, Func<TSource, float> selector) { }

	public static int Sum(IEnumerable<TSource> source, Func<TSource, int> selector) { }

	public static float Sum(IEnumerable<float> source) { }

	public static IEnumerable<TSource> Take(IEnumerable<TSource> source, int count) { }

	private static IEnumerable<TResult> TakeIterator(IEnumerable<TResult> source, int count) { }

	public static IOrderedEnumerable<TSource> ThenBy(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	public static TSource[] ToArray(IEnumerable<TSource> source) { }

	public static Dictionary<TElement, TSource> ToDictionary(IEnumerable<TKey> source, Func<TKey, TElement> keySelector, Func<TKey, TSource> elementSelector, IEqualityComparer<TElement> comparer) { }

	public static Dictionary<TSource, TSource> ToDictionary(IEnumerable<TSource> source, Func<TSource, TSource> keySelector, Func<TSource, TSource> elementSelector) { }

	public static List<TSource> ToList(IEnumerable<TSource> source) { }

	public static IEnumerable<TSource> Union(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	private static IEnumerable<TSource> UnionIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	public static IEnumerable<T16> Where(IEnumerable<T16> source, Func<T16, bool> predicate) { }

}

