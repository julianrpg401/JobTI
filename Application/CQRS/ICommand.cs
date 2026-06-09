namespace Application.CQRS
{
    /// <summary>Marca un objeto como comando que devuelve resultado.</summary>
    public interface ICommand<TResult> { }

    /// <summary>Marca un objeto como comando que no devuelve resultado (void/fire-and-forget).</summary>
    public interface ICommand { }
}
