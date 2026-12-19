using System;
using Unity.Mathematics;
using UnityEngine;

namespace Freya {

	/// <summary>A 3D vector with rational components (ℚ³ instead of ℝ³)</summary>
	[Serializable] public struct rat4 : IEquatable<rat4>,
		IVec2<rat4, rat, rat, rat, rat4, rat, rat4>,
		IRationalVec<rat4, rat, int4> {

		[SerializeField] public rat x;
		[SerializeField] public rat y;
		[SerializeField] public rat z;
		[SerializeField] public rat w;
		public rat4( rat x, rat y, rat z, rat w ) => ( this.x, this.y, this.z, this.w ) = ( x, y, z, w );
		public rat4( int4 v ) => ( x, y, z, w ) = ( v.x, v.y, v.z, v.w );

		public bool Equals( rat4 other ) => throw new NotImplementedException();

		public bool isInteger => throw new NotImplementedException();
		public bool isZero => throw new NotImplementedException();
		public bool isOrthogonal => throw new NotImplementedException();
		public rat4 abs => throw new NotImplementedException();

		public rat4 min( rat4 other ) => throw new NotImplementedException();

		public rat4 max( rat4 other ) => throw new NotImplementedException();

		public rat4 to( rat4 target ) => throw new NotImplementedException();

		public rat magSq => throw new NotImplementedException();

		public rat dot( rat4 other ) => throw new NotImplementedException();

		public rat this[ int i ] => throw new NotImplementedException();
		public rat cmin => throw new NotImplementedException();
		public rat cmax => throw new NotImplementedException();
		public rat csum => throw new NotImplementedException();
		public rat magChebyshev => throw new NotImplementedException();
		public rat magTaxicab => throw new NotImplementedException();

		public int pointSideOfPlane( rat4 planePos, rat4 planeNormal ) => throw new NotImplementedException();

		public rat X => throw new NotImplementedException();
		public rat4 flipX => throw new NotImplementedException();
		public rat4 zeroX => throw new NotImplementedException();
		public rat Y => throw new NotImplementedException();
		public rat4 flipY => throw new NotImplementedException();
		public rat4 zeroY => throw new NotImplementedException();

		public rat projectAlongT( rat4 n ) => throw new NotImplementedException();

		public rat4 projectAlong( rat4 n ) => throw new NotImplementedException();

		public rat projectAlongPerpT( rat4 n ) => throw new NotImplementedException();

		public rat4 projectAlongPerp( rat4 n ) => throw new NotImplementedException();

		public rat wedge( rat4 other ) => throw new NotImplementedException();

		public int quadrant => throw new NotImplementedException();
		public int signedQuadrant => throw new NotImplementedException();
		public int2 quadrantBasisX => throw new NotImplementedException();
		public (int2 x, int2 y) quadrantBasis => throw new NotImplementedException();

		public rat4 complexMul( rat4 other ) => throw new NotImplementedException();

		public rat4 complexConj => throw new NotImplementedException();
		public rat4 rot90 => throw new NotImplementedException();
		public rat4 rotNeg90 => throw new NotImplementedException();
		public rat4 rot180 => throw new NotImplementedException();

		public int4 round( RoundingDirection rounding = RoundingDirection.ToEven ) => throw new NotImplementedException();

		public int4 floorToward0 => throw new NotImplementedException();
		public int4 ceilAwayFrom0 => throw new NotImplementedException();
		public int4 floor => throw new NotImplementedException();
		public int4 ceil => throw new NotImplementedException();
		public int4 sign => throw new NotImplementedException();
		public int4 signSafe => throw new NotImplementedException();

		public rat dot( int4 other ) => throw new NotImplementedException();

		public int4 N => throw new NotImplementedException();
		public int4 D => throw new NotImplementedException();

		public static implicit operator rat4( int4 n ) => throw new NotImplementedException();
		public static rat4 operator -( rat4 a, rat4 b ) => throw new NotImplementedException();
		public static rat4 operator -( rat4 a, int4 b ) => throw new NotImplementedException();

		public static rat4 operator -( int4 a, rat4 b ) => throw new NotImplementedException();
		// public static rat4 operator -( rat4 a, Vector4Int b ) => throw new NotImplementedException();
		// public static rat4 operator -( Vector4Int a, rat4 b ) => throw new NotImplementedException();
	}

}