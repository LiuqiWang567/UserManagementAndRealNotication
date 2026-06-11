using ERP.WebAPI.Data;
using ERP.WebAPI.Filters;
using ERP.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace ERP.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   [ServiceFilter(typeof(JwtAuthorizeFilter))] // 整个控制器需要登录授权
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConnectionMultiplexer _redis;
        // 统一缓存Key，避免硬编码
        private const string UserListCacheKey = "users:all";

        public UsersController(AppDbContext db, IConnectionMultiplexer redis)
        {
            _db = db;
            _redis = redis;
        }

        #region 查询所有用户（原有接口）
        /// <summary>
        /// 查询全部用户（走Redis缓存）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var redisDb = _redis.GetDatabase();
            // 1. 优先查缓存
            var cachedData = await redisDb.StringGetAsync(UserListCacheKey);
            if (cachedData.HasValue)
            {
                var users = JsonSerializer.Deserialize<List<User>>(cachedData.ToString()!);
                return Ok(users);
            }

            // 2. 缓存不存在，查询数据库
            var usersFromDb = await _db.Users.ToListAsync();

            // 3. 写入缓存，10分钟过期
            await redisDb.StringSetAsync(
                UserListCacheKey,
                JsonSerializer.Serialize(usersFromDb),
                TimeSpan.FromMinutes(10));

            return Ok(usersFromDb);
        }
        #endregion

        #region 新增用户
        /// <summary>
        /// 新增用户
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User model)
        {
            // 简单校验
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.PasswordHash))
            {
                return BadRequest(new { Message = "用户名和密码不能为空" });
            }

            // 校验用户名是否已存在
            var existUser = await _db.Users.FirstOrDefaultAsync(u => u.Username == model.Username);
            if (existUser != null)
            {
                return BadRequest(new { Message = "用户名已存在" });
            }
            model.PasswordHash= BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);

            // 数据库新增
            _db.Users.Add(model);
            await _db.SaveChangesAsync();

            // 数据变更 → 清空用户列表缓存，保证下次查询拿到最新数据
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync(UserListCacheKey);

            // Created 201 状态码，返回新增数据
            return Created(string.Empty, model);
        }
        #endregion

        #region 根据ID查询单个用户
        /// <summary>
        /// 根据ID查询单个用户
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { Message = "用户不存在" });
            }
            return Ok(user);
        }
        #endregion

        #region 修改用户
        /// <summary>
        /// 修改用户信息
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User model)
        {
            // 先查原数据
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { Message = "用户不存在" });
            }

            // 更新字段（根据实际业务调整）
            user.Username = model.Username;
            user.PasswordHash = model.PasswordHash;
            user.Role = model.Role;

            await _db.SaveChangesAsync();

            // 数据变更，清空列表缓存
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync(UserListCacheKey);

            return Ok(new { Message = "修改成功", Data = user });
        }
        #endregion

        #region 删除用户
        /// <summary>
        /// 删除用户
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { Message = "用户不存在" });
            }

            // 数据库删除
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            // 数据变更，清空列表缓存
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync(UserListCacheKey);

            return Ok(new { Message = "删除成功" });
        }
        #endregion
    }
}