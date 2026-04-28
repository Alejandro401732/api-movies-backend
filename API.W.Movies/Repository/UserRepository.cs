using API.W.Movies.DAL;
using API.W.Movies.DAL.Models;
using API.W.Movies.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUserByUsernameOrEmailAsync(string usernameOrEmail)
        {
            var key = usernameOrEmail.Trim().ToLower();
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Username.ToLower() == key ||
                    u.Email.ToLower() == key);
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            var key = username.Trim().ToLower();
            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Username.ToLower() == key);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var key = email.Trim().ToLower();
            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Email.ToLower() == key);
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            user.CreatedDate = DateTime.UtcNow;
            await _context.Users.AddAsync(user);
            return await _context.SaveChangesAsync() >= 0;
        }
    }
}
