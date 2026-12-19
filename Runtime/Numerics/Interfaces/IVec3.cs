namespace Freya {

	/// <summary>Operations that are unique to 3D vectors</summary>
	public interface IVec3<V, C, D, W, ProjScalar, ProjVector> : IVec3Base<V, C, D>, IVecProjections<V, ProjScalar, ProjVector>, IWedgeProduct<V, W> {}

}