using AutoMapper;
using TaskHub.DTOs;
using TaskHub.Models;
using TaskHub.Repositories;

namespace TaskHub.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("User ID must be greater than 0");

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found");

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            if (await _userRepository.EmailExistsAsync(createUserDto.Email))
                throw new InvalidOperationException($"Email {createUserDto.Email} already exists");

            var user = _mapper.Map<User>(createUserDto);
            var createdUser = await _userRepository.CreateAsync(user);
            return _mapper.Map<UserDto>(createdUser);
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            if (id <= 0)
                throw new ArgumentException("User ID must be greater than 0");

            if (!await _userRepository.UserExistsAsync(id))
                throw new KeyNotFoundException($"User with ID {id} not found");

            if (!string.IsNullOrEmpty(updateUserDto.Email))
            {
                var existingUser = await _userRepository.GetByIdAsync(id);
                if (existingUser.Email != updateUserDto.Email && 
                    await _userRepository.EmailExistsAsync(updateUserDto.Email))
                    throw new InvalidOperationException($"Email {updateUserDto.Email} already exists");
            }

            var user = _mapper.Map<User>(updateUserDto);
            var updatedUser = await _userRepository.UpdateAsync(id, user);
            return _mapper.Map<UserDto>(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("User ID must be greater than 0");

            return await _userRepository.DeleteAsync(id);
        }
    }
}