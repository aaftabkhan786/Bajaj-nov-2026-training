
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class UsersService
{
    private readonly ICommonRepository<User> _usersRepository;
    private readonly ICommonRepository<Role> _rolesRepository;

    public UsersService(
        ICommonRepository<User> usersRepository,
        ICommonRepository<Role> rolesRepository)
    {
        _usersRepository = usersRepository;
        _rolesRepository = rolesRepository;
    }


    // GET ALL
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _usersRepository.GetAllAsync();
    }

    // GET BY ID
    public async Task<User?> GetUserDetailsAsync(int userId)
    {
        return await _usersRepository.GetByIdAsync(userId);
    }

    // POST
    public async Task<int> RegisterUser(User user)
    {
        // Validate Role
        var role = await _rolesRepository.GetByIdAsync(user.RoleId);

        if (role == null)
            return 0;

        // Hash Password
        user.Password =
            BCrypt.Net.BCrypt.HashPassword(user.Password);

        // Navigation property is not required for insertion
        user.Role = null;

        return await _usersRepository.AddAsync(user);
    }

    // PUT
    public async Task<int> ModifyUser(User user)
    {
        // Validate Role
        var role = await _rolesRepository.GetByIdAsync(user.RoleId);

        if (role == null)
            return 0;

        // Hash the new plain-text password
        user.Password =
            BCrypt.Net.BCrypt.HashPassword(user.Password);

        user.Role = null;

        return await _usersRepository.UpdateAsync(user);
    }

    // DELETE
    public async Task<int> DeleteUser(int userId)
    {
        return await _usersRepository.DeleteAsync(userId);
    }
}
