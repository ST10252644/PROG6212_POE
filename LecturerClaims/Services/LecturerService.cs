using LecturerClaims.Models;
using Microsoft.EntityFrameworkCore;

namespace LecturerClaims.Services
{
    public interface ILecturerService
    {
        IEnumerable<Lecturer> GetAllLecturers();
        Lecturer GetLecturerById(int lecturerId);
        bool UpdateLecturerInfo(Lecturer lecturer);
        Task<IEnumerable<Lecturer>> GetAllLecturersAsync();
    }

    public class LecturerService : ILecturerService
    {
        private readonly LecturerClaimsDbContext _context;

        public LecturerService(LecturerClaimsDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Lecturer> GetAllLecturers()
        {
            return _context.Lecturers.ToList();
        }

        public async Task<IEnumerable<Lecturer>> GetAllLecturersAsync()
        {
            return await _context.Lecturers.ToListAsync();
        }

        public Lecturer GetLecturerById(int lecturerId)
        {
            return _context.Lecturers.FirstOrDefault(l => l.LecturerId == lecturerId);
        }

        public bool UpdateLecturerInfo(Lecturer lecturer)
        {
            var existingLecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerId == lecturer.LecturerId);
            if (existingLecturer != null)
            {
                existingLecturer.FirstName = lecturer.FirstName;
                existingLecturer.Email = lecturer.Email;
                
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        
    }

}
