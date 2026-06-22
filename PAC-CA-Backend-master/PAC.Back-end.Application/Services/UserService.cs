using PAC.Back_end.Application.DTOs.User;
using PAC.Back_end.Application.DTOs.User.Login;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly ITokenService _tokenService;

    public UserService(IUserRepository repository, ITokenService tokenService)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
    }


    private static UserDTO MapToDTO(User user)
    {
        return new UserDTO
        {
            Id = user.Id,
            Username = user.Username,
            Niveau = user.Niveau,
            Email = user.Email,
            Password = user.Password
        };
    }

    public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(MapToDTO);
    }

    public async Task<UserDTO?> GetUserByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? null : MapToDTO(user);
    }

    public async Task<UserDTO> AddUserAsync(CreateUserDTO dto)
    {
        // Check uniqueness
        if (await _repository.ExistsByEmailAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        if (await _repository.ExistsByUsernameAsync(dto.Username))
            throw new InvalidOperationException("Username already exists.");

        var user = new User(
            dto.Email,
            dto.Password,
            dto.Username,
            dto.Niveau
        );

        var created = await _repository.AddAsync(user);
        return MapToDTO(created);
    }

    public async Task UpdateUserAsync(UpdateUserDTO dto)
    {
        var user = await _repository.GetByIdAsync(dto.Id);

        if (user == null)
            throw new Exception("User not found.");

        // Check uniqueness if email or username changed
        if (user.Email != dto.Email && await _repository.ExistsByEmailAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        if (user.Username != dto.Username && await _repository.ExistsByUsernameAsync(dto.Username))
            throw new InvalidOperationException("Username already exists.");

        // Use domain methods
        user.ChangeUsername(dto.Username);
        user.ChangeNiveau(dto.Niveau);
        user.UpdatePassword(dto.Password);

        await _repository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO dto)
    {
        var user = await _repository.GetByEmailAsync(dto.Email);

        if (user == null || user.Password != dto.Password)
            throw new Exception("Invalid credentials.");

        var token = _tokenService.GenerateToken(user);

        return new LoginResponseDTO
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            Token = token
        };
    }

}
