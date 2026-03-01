using AutoMapper;
using models;
using models.Dtos;
using models.Entities; // Corrected namespace for UserRole

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserAppRelatedInfoDto, UserEntity>();
        CreateMap<UserEntity, UserTasks>();
        CreateMap<UserEmailDto, UserEntity>();
        CreateMap<UserEntity, PetNameDto>();
        CreateMap<TaskItemDto, TaskEntity>();
        CreateMap<TaskEntity, TaskItemDto>();
        CreateMap<TaskEntity, TaskItemDto>();

    }
}