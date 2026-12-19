using UnityEditor;

namespace Freya {

	public interface IVecProjections<V, ProjScalar, ProjVector> {
		/// <summary>Gets the scalar projection <c>t</c>-value of <c>v</c> when projected along <c>n</c></summary>
		/// <param name="n">The vector to project along. This vector does not need to be normalized,
		/// but if it is, the t-value is also the distance along that vector</param>
		public ProjScalar projectAlongT( V n ); // => math.dot( v, n ) / math.dot( n, n );

		/// <summary>Projects onto the vector <c>n</c></summary>
		/// <param name="n">The vector to project along/to</param>
		public ProjVector projectAlong( V n ); // => n * projectAlongT( v, n )

		/// <summary>Gets the perpendicular scalar projection <c>t</c>-value of <c>v</c> when projected along <c>n</c>.
		/// Perpendicular projections put the right angle at <c>v</c> instead of on <c>n</c></summary>
		/// <param name="n">The vector to project along. This vector does not need to be normalized,
		/// but if it is, the t-value is also the distance along that vector</param>
		public ProjScalar projectAlongPerpT( V n ); // => dot( v, v ) / dot( v, n );

		/// <summary>Projects perpendicularly onto the vector <c>n</c>.
		/// Perpendicular projections put the right angle at <c>v</c> instead of on <c>n</c></summary>
		/// <param name="n">The vector to project along/to</param>
		public ProjVector projectAlongPerp( V n ); // => n * projectionTValuePerp( v, n )

		/// <summary>Decomposes this vector along <c>n</c></summary>
		/// <param name="n">The vector to project along and across</param>
		public (ProjVector along, ProjVector across) decomposeAlong( V n ) => default; // => ( proj(v,n), x - proj(v,n) )
	}

}