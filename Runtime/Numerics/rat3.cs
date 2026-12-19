using System;
using Unity.Mathematics;
using UnityEngine;

namespace Freya {

	/// <summary>A 3D vector with rational components (ℚ³ instead of ℝ³)</summary>
	[Serializable] public struct rat3 : IEquatable<rat3>,
		IVec2<rat3, rat, rat, rat, rat3, rat, rat3>,
		IRationalVec<rat3, rat, int3> {

		[SerializeField] public rat x;
		[SerializeField] public rat y;
		[SerializeField] public rat z;
		public rat3( rat x, rat y, rat z ) => ( this.x, this.y, this.z ) = ( x, y, z );
		public rat3( int3 v ) => ( x, y, z ) = ( v.x, v.y, v.z );

		public bool Equals( rat3 other ) => throw new NotImplementedException();

		public bool isInteger => throw new NotImplementedException();
		public bool isZero => throw new NotImplementedException();
		public bool isOrthogonal => throw new NotImplementedException();
		public rat3 abs => throw new NotImplementedException();

		public rat3 min( rat3 other ) => throw new NotImplementedException();

		public rat3 max( rat3 other ) => throw new NotImplementedException();

		public rat3 to( rat3 target ) => throw new NotImplementedException();

		public rat magSq => throw new NotImplementedException();

		public rat dot( rat3 other ) => throw new NotImplementedException();

		public rat this[ int i ] => throw new NotImplementedException();
		public rat cmin => throw new NotImplementedException();
		public rat cmax => throw new NotImplementedException();
		public rat csum => throw new NotImplementedException();
		public rat magChebyshev => throw new NotImplementedException();
		public rat magTaxicab => throw new NotImplementedException();

		public int pointSideOfPlane( rat3 planePos, rat3 planeNormal ) => throw new NotImplementedException();

		public rat X => throw new NotImplementedException();
		public rat3 flipX => throw new NotImplementedException();
		public rat3 zeroX => throw new NotImplementedException();
		public rat Y => throw new NotImplementedException();
		public rat3 flipY => throw new NotImplementedException();
		public rat3 zeroY => throw new NotImplementedException();

		public (rat3 along, rat3 across) decomposeAlong( rat3 n ) => throw new NotImplementedException();

		public rat projectAlongT( rat3 n ) => throw new NotImplementedException();

		public rat3 projectAlong( rat3 n ) => throw new NotImplementedException();

		public rat projectAlongPerpT( rat3 n ) => throw new NotImplementedException();

		public rat3 projectAlongPerp( rat3 n ) => throw new NotImplementedException();

		public rat wedge( rat3 other ) => throw new NotImplementedException();

		public int quadrant => throw new NotImplementedException();
		public int signedQuadrant => throw new NotImplementedException();
		public int2 quadrantBasisX => throw new NotImplementedException();
		public (int2 x, int2 y) quadrantBasis => throw new NotImplementedException();

		public rat3 complexMul( rat3 other ) => throw new NotImplementedException();

		public rat3 complexConj => throw new NotImplementedException();
		public rat3 rot90 => throw new NotImplementedException();
		public rat3 rotNeg90 => throw new NotImplementedException();
		public rat3 rot180 => throw new NotImplementedException();

		public int3 round( RoundingDirection rounding = RoundingDirection.ToEven ) => throw new NotImplementedException();

		public int3 floorToward0 => throw new NotImplementedException();
		public int3 ceilAwayFrom0 => throw new NotImplementedException();
		public int3 floor => throw new NotImplementedException();
		public int3 ceil => throw new NotImplementedException();
		public int3 sign => throw new NotImplementedException();
		public int3 signSafe => throw new NotImplementedException();

		public rat dot( int3 other ) => throw new NotImplementedException();

		public int3 N => throw new NotImplementedException();
		public int3 D => throw new NotImplementedException();

		public static implicit operator rat3( int3 n ) => throw new NotImplementedException();
		public static rat3 operator -( rat3 a, rat3 b ) => throw new NotImplementedException();
		public static rat3 operator -( rat3 a, int3 b ) => throw new NotImplementedException();
		public static rat3 operator -( int3 a, rat3 b ) => throw new NotImplementedException();
		public static rat3 operator -( rat3 a, Vector3Int b ) => throw new NotImplementedException();
		public static rat3 operator -( Vector3Int a, rat3 b ) => throw new NotImplementedException();

	}

}