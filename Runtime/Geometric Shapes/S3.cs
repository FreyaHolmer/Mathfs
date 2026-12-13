// by Freya Holmér (https://github.com/FreyaHolmer/Mathfs)

using Unity.Mathematics;
using UnityEngine;

namespace Freya {

	/// <summary>The 3D topological space of the surface of a 4D sphere</summary>
	public static class S3 {

		/// <summary>The 8 poles of this sphere</summary>
		public static readonly float4[] POLES = {
			new(-1, 00, 00, 00), new(+1, 00, 00, 00),
			new(00, -1, 00, 00), new(00, +1, 00, 00),
			new(00, 00, -1, 00), new(00, 00, +1, 00),
			new(00, 00, 00, -1), new(00, 00, 00, +1),
		};

		/// <summary>The 8 poles of this sphere as unit quaternions</summary>
		public static readonly quatUnit[] POLES_QUAT = {
			new(-1, 00, 00, 00), new(+1, 00, 00, 00),
			new(00, -1, 00, 00), new(00, +1, 00, 00),
			new(00, 00, -1, 00), new(00, 00, +1, 00),
			new(00, 00, 00, -1), new(00, 00, 00, +1),
		};

	}

}