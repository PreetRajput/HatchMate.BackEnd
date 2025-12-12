using AutoMapper;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace WebApplication1 // Replace with your Service project namespace
{
    public class UserService
    {
        // Dependencies (JWT service, Mapper, and MongoDB collection)
        private readonly JWTservice _jwt;
        private readonly IMapper _mapper;
        private readonly IMongoCollection<UserEntity> _users;

        public UserService(JWTservice jwt, IMapper mapper, IMongoCollection<UserEntity> users)
        {
            _jwt = jwt;
            _users = users;
            _mapper = mapper;
        }

        public async Task<UserAuthResponseDto> UpsertAndAuthenticate(UserEmailDto userEmailDto)
        {
            // 1. **AUTHORITATIVE SERVER CHECK (The "Find" part)**
            var filter = Builders<UserEntity>.Filter.Eq(u => u.Email, userEmailDto.Email);
            var userEntity = await _users.Find(filter).FirstOrDefaultAsync();

            if (userEntity != null)
            {
                return null;
                // 2. USER NOT FOUND: CREATE NEW ACCOUNT (The "Insert" part)
               
            }
            userEntity = _mapper.Map<UserEntity>(source: userEmailDto);

            // --- CRITICAL: FULFILL ALL REQUIRED FIELDS ---
            userEntity.Id = Guid.NewGuid();

            // 3. INSERT NEW USER TO DATABASE
            await _users.InsertOneAsync(userEntity);
            // ELSE: userEntity is the existing user (no insert needed)

            // 4. AUTHENTICATE AND GENERATE TOKEN (using final authoritative data)
            // Ensure your GenerateToken method accepts all necessary claims (Id is vital)
            var token = _jwt.GenerateToken(userEntity.Email);

            // 5. ASSEMBLE AND RETURN SECURE RESPONSE DTO
            return new UserAuthResponseDto
            {
                Email = userEntity.Email,
                Token = token,
                Id = userEntity.Id
            };
        }

        // --- Helper Function ---
        
    }
}