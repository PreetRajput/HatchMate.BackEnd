using AutoMapper;
using models;
using models.Dtos;
using models.Entities; // Corrected namespace for UserRole

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserEmailDto, UserEntity>();
        CreateMap<UserAppRelatedInfoDto, UserEntity>();
    }
}