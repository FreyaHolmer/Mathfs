namespace Freya {

	/// <summary>Operations that are unique to 4D vectors</summary>
	public interface IVec4<V, C, D, ProjScalar, ProjVector> : IVec4Base<V, C, D>, IVecProjections<V, ProjScalar, ProjVector> /*todo: , IWedgeProduct<V, W>*/ {}

}