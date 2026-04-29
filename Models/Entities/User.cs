using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    [SugarTable("t_user")]
    public class User
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        [SugarColumn(ColumnName = "username", Length = 50)]
        public string Username { get; set; } = null!;

        [SugarColumn(ColumnName = "password_hash", Length = 200)]
        public string PasswordHash { get; set; } = null!;

        /// <summary>
        /// 登录 Token（简单 GUID 方式）
        /// </summary>
        [SugarColumn(ColumnName = "token", Length = 100, IsNullable = true)]
        public string? Token { get; set; }

        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
