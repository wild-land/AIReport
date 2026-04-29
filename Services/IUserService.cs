namespace AIStatement.Api.Services
{
    using AIStatement.Api.Models.Entities;

    public interface IUserService
    {
        /// <summary>
        /// 用户注册
        /// </summary>
        Task<User?> RegisterAsync(string username, string password);

        /// <summary>
        /// 用户登录，成功返回 User（含 Token），失败返回 null
        /// </summary>
        Task<User?> LoginAsync(string username, string password);

        /// <summary>
        /// 根据 Token 获取用户
        /// </summary>
        Task<User?> GetUserByTokenAsync(string token);

        /// <summary>
        /// 根据 ID 获取用户
        /// </summary>
        Task<User?> GetUserByIdAsync(long id);
    }
}
