using System;
using Unity.Mathematics;

namespace Freya {

	public interface ISignedNumber<out R> : INumberBase {
		/// <summary>Returns the sign of this number. Either -1, 0, or 1</summary>
		public R sign { get; }
		/// <summary>Returns the sign of this number. Either -1 or 1. Returns 1 if x is 0 or NaN</summary>
		public R signSafe { get; }
	}

	public static partial class mathfs {
		/// <inheritdoc cref="ISignedNumber{T}.sign" />
		public static T sign<T>( T v ) where T : ISignedNumber<T> => v.sign;

		/// <inheritdoc cref="ISignedNumber{T}.signSafe" />
		public static T signSafe<T>( T v ) where T : ISignedNumber<T> => v.signSafe;
	}

}