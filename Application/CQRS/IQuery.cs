namespace Application.CQRS
{
    /// <summary>Marca un objeto como query (lectura). No modifica estado.</summary>
    public interface IQuery<TResult> { }
}
