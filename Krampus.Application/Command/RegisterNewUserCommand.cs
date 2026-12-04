using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.PasswordPolicy;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class RegisterNewUserCommand(UserDto userDto) : ICommand<bool>
{
    public UserDto UserDto { get; } = userDto;
}

public class RegisterNewUserCommandHandler(IUserRepository _userRepository, IUnitOfWork uow, IPasswordHash hasher) : ICommandHandler<RegisterNewUserCommand, bool>
{
    public async Task<bool> Handle(RegisterNewUserCommand command, CancellationToken cancellationToken)
    {
        if (await _userRepository.EmailExistsAsync(command.UserDto.Email, cancellationToken))
            throw new ConflictException("Email already registered.");

        if (!PasswordPolicy.IsValid(command.UserDto.Password))
            throw new BadRequestException("Password does not meet the required policy.");

        var user = new User { Email = command.UserDto.Email, DisplayName = command.UserDto.DisplayName };
        hasher.SetPassword(user, command.UserDto.Password);

        _userRepository.Add(user);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}