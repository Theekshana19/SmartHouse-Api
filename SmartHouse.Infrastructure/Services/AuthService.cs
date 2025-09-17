using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;
using SmartHouse.Domain.Models.ReseponseModels;
using SmartHouse.Infrastructure.Interfaces;

namespace SmartHouse.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IConfiguration _configuration;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IConfiguration configuration,
            IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _configuration = configuration;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<LoginResponse> LoginAsync(UserLoginDto loginDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email);

            if (user == null || !_passwordService.VerifyPassword(user.PasswordHash, loginDto.Password))
            {
                throw new ValidationException("Invalid email or password");
            }

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken(user.Id);
            await _refreshTokenRepository.CreateAsync(refreshToken);

            return new LoginResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Token = token,
                RefreshToken = refreshToken.Token,
                Phone = user.PhoneNumber,
                address = user.Address
            };
        }

        public async Task<LoginResponse> RegisterUserAsync(UserRegistrationDto userDto)
        {
            bool emailExists = await _userRepository.EmailExistsAsync(userDto.Email);
            if (emailExists)
            {
                throw new ValidationException("Email already in use");
            }

            if (userDto.Password != userDto.ConfirmPassword)
            {
                throw new ValidationException("Passwords do not match");
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                PasswordHash = _passwordService.HashPassword(userDto.Password),
                PhoneNumber = userDto.PhoneNumber,
                Address = userDto.Address,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            var token = GenerateJwtToken(createdUser);
            var refreshToken = GenerateRefreshToken(createdUser.Id);
            await _refreshTokenRepository.CreateAsync(refreshToken);

            return new LoginResponse
            {
                Id = createdUser.Id,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Email = createdUser.Email,
                Token = token,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

            if (storedToken == null ||
                storedToken.ExpiryDate <= DateTime.UtcNow ||
                storedToken.IsRevoked)
            {
                throw new ValidationException("Invalid or expired refresh token");
            }

            var user = await _userRepository.GetByIdAsync(storedToken.UserId);
            if (user == null)
            {
                throw new ValidationException("User not found");
            }

            var token = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken(user.Id);
            await _refreshTokenRepository.CreateAsync(newRefreshToken);

            storedToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(storedToken);

            return new LoginResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                address = user.Address,
                Token = token,
                RefreshToken = newRefreshToken.Token
            };
        }

        public async Task LogoutAsync()
        {
            await Task.CompletedTask;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }

        public async Task<UserDto> GetUserByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName),
                new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpiryInHours"])),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private RefreshToken GenerateRefreshToken(Guid userId)
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Token = Guid.NewGuid().ToString(),
                ExpiryDate = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["Jwt:RefreshTokenExpiryInDays"])),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };
        }

        public async Task<UserDto> UpdateProfileAsync(Guid userId, UserUpdateDto userUpdateDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ValidationException("User not found");
            }

            // Update only the fields that are provided
            if (!string.IsNullOrEmpty(userUpdateDto.FirstName))
                user.FirstName = userUpdateDto.FirstName;
            if (!string.IsNullOrEmpty(userUpdateDto.LastName))
                user.LastName = userUpdateDto.LastName;
            if (!string.IsNullOrEmpty(userUpdateDto.Phone))
                user.PhoneNumber = userUpdateDto.Phone;
            if (!string.IsNullOrEmpty(userUpdateDto.Address))
                user.Address = userUpdateDto.Address;
            if (!string.IsNullOrEmpty(userUpdateDto.Email))
                user.Email = userUpdateDto.Email;

            var updatedUser = await _userRepository.UpdateAsync(user);

            return new UserDto
            {
                Id = updatedUser.Id,
                FirstName = updatedUser.FirstName,
                LastName = updatedUser.LastName,
                Email = updatedUser.Email,
                Phone = updatedUser.PhoneNumber,
                Address = updatedUser.Address
            };
        }

    }
}
