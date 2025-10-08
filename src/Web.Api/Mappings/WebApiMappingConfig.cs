using Application.Todos.Create;
using Application.Users.Register;
using Domain.Todos;
using Mapster;
using CreateTodoEndpoint = Web.Api.Endpoints.Todos.Create;
using RegisterUserEndpoint = Web.Api.Endpoints.Users.Register;

namespace Web.Api.Mappings;

public static class WebApiMappingConfig
{
    public static void Configure()
    {
        ConfigureTodoMappings();
        ConfigureUserMappings();
    }

    private static void ConfigureTodoMappings()
    {
        TypeAdapterConfig<CreateTodoEndpoint.Request, CreateTodoCommand>
            .NewConfig()
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.Labels, src => src.Labels)
            .Map(dest => dest.Priority, src => (Priority)src.Priority)
            .Ignore(dest => dest.UserId);
    }

    private static void ConfigureUserMappings()
    {
        TypeAdapterConfig<RegisterUserEndpoint.Request, RegisterUserCommand>
            .NewConfig()
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.Password, src => src.Password);
    }
}