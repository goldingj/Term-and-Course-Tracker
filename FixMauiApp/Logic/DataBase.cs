using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using FixMauiApp.Models;

namespace FixMauiApp.Logic
{
    public static class DataBase
    {
        static SQLiteAsyncConnection _database;

        public static async Task InitializeAsync()
        {
            if (_database != null)
                return;
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "FixMauiApp.db");
            _database = new SQLiteAsyncConnection(databasePath);
            await _database.CreateTableAsync<Models.Term>();
            await _database.CreateTableAsync<Models.Course>();
            await _database.CreateTableAsync<Models.Assessment>();
        }

        public static Task<List<Term>> GetTerms() => _database.Table<Term>().ToListAsync();
        public static Task<int> AddTerm(Term term) => _database.InsertAsync(term);
        public static Task<int> UpdateTerm(Term term) => _database.UpdateAsync(term);
        public static Task<int> DeleteTerm(Term term) => _database.DeleteAsync(term);



        public static Task<List<Course>> GetCourses(int termId) => _database.Table<Course>().Where(c =>c.TermId == termId).ToListAsync();
        public static Task<Course> GetCourse(int courseId) => _database.Table<Course>().Where(c => c.CourseID == courseId).FirstOrDefaultAsync();
        public static Task<int> AddCourse(Course course) => _database.InsertAsync(course);
        public static Task<int> UpdateCourse(Course course) => _database.UpdateAsync(course);
        public static Task<int> DeleteCourse(Course course) => _database.DeleteAsync(course);



        public static Task<List<Assessment>> GetAssessments(int courseId) => _database.Table<Assessment>().Where(a => a.CourseId == courseId).ToListAsync();
        public static Task<int> AddAssessment(Assessment assessment) => _database.InsertAsync(assessment);
        public static Task<int> UpdateAssessment(Assessment assessment) => _database.UpdateAsync(assessment);
        public static Task<int> DeleteAssessment(Assessment assessment) => _database.DeleteAsync(assessment);
    }
}
