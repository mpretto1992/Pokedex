namespace Pokedex.Api.Mappers;

public interface IResponseMapper<TSource, TDestination>
{
    TDestination MapFrom(TSource source);
}