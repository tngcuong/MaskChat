using MaskChat.Src.Application.DTOs.User;
using MaskChat.Src.Domain;
using MaskChat.Src.Infrastructure.Database;

namespace MaskChat.Src.Infrastructure.Infrastructure.Repository
{
    public interface IUserRepository
    {
        Task<Account> GetByIdAsync(int id);
        Task<IEnumerable<Account>> GetAllAsync();
        Task<UserList> GetUserListAsync(UserQuery query);
        Task<Account> AddAsync(Account user);
        Task<Account> UpdateAsync(int userId, Account user);
        Task<Account> DeleteAsync(Account user);
        Task<Account> GetUserByEmail(string email);
    }

    public class UserList
    {
        public IEnumerable<Account> Users { get; set; } = [];
        public int Total { get; set; }
    }

    public class UserRepository : IUserRepository
    {
       private readonly MaskChatDbContext _dbContext;

         public UserRepository(MaskChatDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Account> AddAsync(Account user)
        {
            var result = await _dbContext.Accounts.AddAsync(user);

            // Save changes
            await _dbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<Account> DeleteAsync(Account user)
        {

            // Remove user from database
            var result = _dbContext.Accounts.Remove(user);

            // Save changes
            await _dbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            var users = _dbContext.Accounts.AsEnumerable();

            return users;
        }

        public async Task<Account> GetByIdAsync(int id)
        {
            var user = await _dbContext.Accounts.FindAsync(id);

            return user;
        }

        public async Task<Account> GetUserByEmail(string email)
        {
            var user = _dbContext.Accounts.FirstOrDefault(u => u.Email == email);

            return user;
        }

        public async Task<UserList> GetUserListAsync(UserQuery query)
        {
            string searchKeyword = query.Search ?? "";
            int page = query.Page < 1 ? 1 : query.Page;
            int pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

            var q = _dbContext.Accounts
              .Where(u => u.Email.ToLower().Contains(searchKeyword.ToLower()) || u.FullName.ToLower().Contains(searchKeyword.ToLower()))
              .AsQueryable();

            var total = q.Count();

            var users = q
              .Skip((page - 1) * pageSize)
              .Take(pageSize)
              .ToList();

            return new UserList { Users = users, Total = total };
        }

        public async Task<Account> UpdateAsync(int userId, Account user)
        {
            var u = await _dbContext.Accounts.FindAsync(userId);

            if (u == null) return null;

            var result = _dbContext.Accounts.Update(user);
            // Save changes
            await _dbContext.SaveChangesAsync();

            return result.Entity;
        }
    }
}
