namespace KwikBilla.Application.Abstractions
{
    public interface IPdfGenerator<T>
    {
        byte[] Generate(T data);
    }
}