using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.PasswordPolicy;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class RegisterNewUserCommand(UserDto userDto) : ICommand<ApiResponse>
{
    public UserDto UserDto { get; } = userDto;
}

public class RegisterNewUserCommandHandler(IUserRepository _userRepository, IUnitOfWork uow, IPasswordHash hasher) : ICommandHandler<RegisterNewUserCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(RegisterNewUserCommand command, CancellationToken cancellationToken)
    {
        if (await _userRepository.EmailExistsAsync(command.UserDto.Email, cancellationToken))
            throw new ConflictException("Email already registered.");

        if (!PasswordPolicy.IsValid(command.UserDto.Password))
            throw new BadRequestException("Password does not meet the required policy.");

        var user = new User { Email = command.UserDto.Email, DisplayName = command.UserDto.DisplayName };
        hasher.SetPassword(user, command.UserDto.Password);

        _userRepository.Add(user);

        await uow.SaveChangesAsync(cancellationToken);
        
        return ApiResponse.Ok("User registered successfully.");
    }
}