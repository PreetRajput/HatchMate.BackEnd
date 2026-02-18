using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace WebApplication1.services // Replace with your Service project namespace
{
    public class UserService
    {
        // Dependencies (JWT service, Mapper, and MongoDB collection)
        private readonly JWTservice _jwt;
        private readonly IMapper _mapper;
        private readonly IMongoCollection<UserEntity> _users;

        public UserService(JWTservice jwt, IMapper mapper, MongoDBService mongo)
        {
            _jwt = jwt;
            _users = mongo.GetCollection<UserEntity>("UserDetails"); 
            _mapper = mapper;
        }

        public async Task<UserAuthResponseDto> UpsertAndAuthenticate(UserEmailDto userEmailDto)
        {
            var filter = Builders<UserEntity>.Filter.Eq(u => u.Email, userEmailDto.Email);
            var userEntity = await _users.Find(filter).FirstOrDefaultAsync();
            var isNewUser = false;
            if (userEntity == null)
            {
                isNewUser = true;
                Console.WriteLine("new user");
                userEntity = _mapper.Map<UserEntity>(source: userEmailDto);

                userEntity.Id = Guid.NewGuid();
                
                var newtoken = _jwt.GenerateToken(userEntity.Id, userEntity.Email);

                return new UserAuthResponseDto
                {
                    Token = newtoken,
                    IsNewUser = isNewUser,
                };
            }
            
            isNewUser = false;
            
            var token = _jwt.GenerateToken(userEntity.Id, userEntity.Email);

            return new UserAuthResponseDto
            {
                Token = token,
                IsNewUser = isNewUser,
            };
        }

        public async Task UpdateTasks(Guid userId, UserTasks dto)
        {
            Console.WriteLine("entered the uodatedTasks field");
            var filter = Builders<UserEntity>.Filter.Eq(u => u.Id, userId);

            var update = Builders<UserEntity>.Update.Set(u => u.Tasks, dto.Tasks);

            var result = await _users.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                throw new Exception("User not found");
        }

        // --- Helper Function ---
    }
}