namespace Freya {

	public interface IEuclideanMag<S> : ISqrMag<S> {
		/// <summary>The euclidean magnitude of this vector</summary>
		public S mag { get; }
	}

}