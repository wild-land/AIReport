using SqlSugar;
using AIStatement.Api.Models.Entities;

namespace AIStatement.Api.Services
{
    public class UserService : IUserService
    {
        private readonly ISqlSugarClient _db;

        public UserService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<User?> RegisterAsync(string username, string password)
        {
            // 检查用户名是否已存在
            var existing = await _db.Queryable<User>()
                .Where(u => u.Username == username)
                .FirstAsync();

            if (existing != null)
            {
                return null; // 用户名已存在
            }

            // 使用 BCrypt 加密密码
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Token = Guid.NewGuid().ToString("N"), // 生成 Token
                CreatedAt = DateTime.Now
            };

            await _db.Insertable(user).ExecuteReturnIdentityAsync();
            return user;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _db.Queryable<User>()
                .Where(u => u.Username == username)
                .FirstAsync();

            if (user == null)
            {
                return null;
            }

            // 验证密码
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return null;
            }

            // 更新 Token
            user.Token = Guid.NewGuid().ToString("N");
            await _db.Updateable(user).UpdateColumns(u => u.Token).ExecuteCommandAsync();

            return user;
        }

        public async Task<User?> GetUserByTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            return await _db.Queryable<User>()
                .Where(u => u.Token == token)
                .FirstAsync();
        }

        public async Task<User?> GetUserByIdAsync(long id)
        {
            return await _db.Queryable<User>()
                .Where(u => u.Id == id)
                .FirstAsync();
        }
    }
}
