namespace Freya {

	public interface IRationalVec<V,C,R> : IRoundable<R>, ISignedNumber<R>, IDotProduct<R, C> {
		/// <summary>The numerator, as an int2 vector</summary>
		public R N { get; }
		/// <summary>The denominator, as an int2 vector</summary>
		public R D { get; }
	}

}