using System.Collections.Generic;
using System.Linq;
using CMCS.Prototype.Models;

namespace CMCS.Prototype.Services
{
    public class ClaimStoreService
    {
        // List to hold all claims in memory (replace with database in future)
        public List<Claim> Claims { get; set; } = new List<Claim>();
        public List<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
        
        private int _nextId = 1;
        private int _nextDocId = 1;
        private int _nextLecturerId = 1;

        public ClaimStoreService()
        {
            // seed sample lecturers
            Lecturers.Add(new Lecturer { Id = _nextLecturerId++, FullName = "Alice Johnson", HourlyRate = 350.0, Email = "alice@example.com" });
            Lecturers.Add(new Lecturer { Id = _nextLecturerId++, FullName = "Bob Smith", HourlyRate = 400.0, Email = "bob@example.com" });
        }
        public Lecturer GetLecturerById(int id) => Lecturers.FirstOrDefault(l => l.Id == id);
        public Lecturer FindLecturerByName(string name) => Lecturers.FirstOrDefault(l => l.FullName.Equals(name, System.StringComparison.OrdinalIgnoreCase));

        // Get next claim Id
        public int NextId()
        {
            return _nextId++;
        }

        // Get next document Id
        public int NextDocumentId()
        {
            return _nextDocId++;
        }

        // Save changes (no-op for in-memory store)
        public void Save()
        {
            // In real application, persist to database
        }
    }
}
