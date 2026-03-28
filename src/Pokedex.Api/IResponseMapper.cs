namespace Pokedex.Api;

public interface IResponseMapper<TSource, TDestination>
{
    TDestination MapFrom(TSource source);
}