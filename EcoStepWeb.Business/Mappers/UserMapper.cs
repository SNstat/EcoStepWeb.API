using EcoStepWeb.Business.DTOs;
using EcoStepWeb.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace EcoStepWeb.Business.Mappers;

#pragma warning disable RMG012
#pragma warning disable RMG020

[Mapper]
public partial class UserMapper
{
    public partial UserDto MapUserToDto(User user);

    public partial IQueryable<UserDto> MapUsersToDtos(IQueryable<User> users);
}
