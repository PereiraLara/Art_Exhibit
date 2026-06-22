using PAC.Back_end.Application.DTOs.User;
using PAC.Back_end.Application.DTOs.User.Login;


namespace PAC.Back_end.Application.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserDTO>> GetAllUsersAsync();
    Task<UserDTO?> GetUserByIdAsync(int id);
    Task<UserDTO> AddUserAsync(CreateUserDTO userDto);
    Task UpdateUserAsync(UpdateUserDTO userDto);
    Task DeleteUserAsync(int id); 
    Task<LoginResponseDTO> LoginAsync(LoginRequestDTO userDto); 

}
