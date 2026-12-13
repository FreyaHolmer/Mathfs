using Freya;
using Unity.Mathematics;

namespace Freya {

	public struct unitArc3D {
		public float3x3 basis; // X = tangent dir, Y = bitangent, Z = normal/start point
		public float length;

		public float3 Tangent1 => EvalTangent( length );
		public float3 Tangent0 => basis.c0; // the direction of the arc

		public float3 P1 => Eval( length );
		public float3 Normal1 => Eval( length );
		public float3 P0 => basis.c2; // same as normal0
		public float3 Normal0 => basis.c2; // the normal at the start of the arc

		public float3 Bitangent => basis.c1; // the "plane" normal of the great arc

		public unitArc3D( float3x3 basisTBN, float length = Mathfs.TAU ) {
			this.basis = basisTBN;
			this.length = length;
		}

		public static unitArc3D FromPointBitangent( float3 p0, float3 bitangent, float length = Mathfs.TAU ) {
			float3 Z = p0;
			float3 Y = bitangent;
			float3 X = math.cross( Y, Z );
			return new unitArc3D( new float3x3( X, Y, Z ), length );
		}

		public static unitArc3D FromPointTangent( float3 p0, float3 tangent0, float length = Mathfs.TAU ) {
			float3 Z = p0;
			float3 X = tangent0;
			float3 Y = math.cross( Z, X );
			return new unitArc3D( new float3x3( X, Y, Z ), length );
		}

		public void ClampLengthToHorizonIntersection() {
			float3 horizonPt = math.normalize( math.cross( Bitangent, new float3( 0, 0, 1 ) ) );
			length = length.AtMost( Mathfs.AngleBetweenPreNormalized( Normal0, horizonPt ) );
		}

		public float3 EvalByT( float t ) => Eval( t * length );

		public float3 Eval( float arcLength ) {
			// -Z is local cosine/X axis
			// X is local sine/Y axis
			math.sincos( arcLength, out float s, out float c );
			return Normal0 * c + Tangent0 * s;
		}

		public (float3 point, float3 tangent) EvalPT( float arcLength ) {
			math.sincos( arcLength, out float s, out float c );
			return ( Normal0 * c + Tangent0 * s, Normal0 * -s + Tangent0 * c );
		}

		public float3 EvalTangent( float arcLength ) {
			math.sincos( arcLength, out float s, out float c );
			return Normal0 * -s + Tangent0 * c;
		}

	}

}