using AutoMapper;
using FilmesApi.Data.Dtos;
using FilmesApi.Models;

namespace FilmesApi.Profiles
{
    public class CinemaProfile : Profile
    {
        public CinemaProfile()
        {
            CreateMap<CreateCinemaDto, Cinema>();
            CreateMap<UpdateCinemaDto, Cinema>();

            //Mapeamento entre Cinema e ReadCinemaDto
            //Ensinando o automapper a mapear o ReadCinemaDto para o Endereco
            CreateMap<Cinema, ReadCinemaDto>()
                .ForMember(cinemaDto => cinemaDto.Endereco, 
                    opt => opt.MapFrom(cinema => cinema.Endereco));
        }
    }
}
