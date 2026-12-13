using Unity.Mathematics;

namespace Freya {

	public static class Sphere {

		/// <summary>Returns a basis on the surface of the sphere, given a 2D position and direction,
		/// where X is the tangent aligned with the 2D direction, Y is the bitangent, and Z is the surface normal</summary>
		public static float3x3 GetTangentBasisFrom2DPointTangent( float2 p2d, float2 d2d ) {
			float3 p0 = new(p2d.x, p2d.y, math.sqrt( ( 1f - p2d.magSq() ).Clamp01() ));
			float3 Z = p0; // normal and p0 are interchangable due to unit sphere
			float3 dNormal = new(d2d.rot90(), 0); // math.cross( float3(0,0,1), new float3( d2d, 0 ) );
			float3 X = math.normalize( math.cross( dNormal, Z ) );
			float3 Y = math.cross( Z, X );
			return new float3x3( X, Y, Z );
		}

	}

}