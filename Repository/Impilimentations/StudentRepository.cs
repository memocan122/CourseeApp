using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;
using CourseApp.Repository.Interfaces;

namespace CourseApp.Repository.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly List<Student> _students = new();
        private int _counter = 1;

        public Student Create(Student student)
        {
            student.Id = _counter++;
            _students.Add(student);
            return student;
        }

        public bool Delete(int id)
        {
            var student = GetById(id);
            if (student == null) return false;
            _students.Remove(student);
            return true;
        }

        public List<Student> GetAll() => _students;

        public Student GetById(int id) => _students.FirstOrDefault(x => x.Id == id);

        public List<Student> GetByAge(int age) => _students.Where(x => x.Age == age).ToList();

        public List<Student> GetByGroupId(int groupId) =>
            _students.Where(x => x.Group != null && x.Group.Id == groupId).ToList();

        public List<Student> SearchByNameOrSurname(string keyword) =>
            _students.Where(x =>
                x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                x.Surname.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        public Student Update(Student student)
        {
            var existing = GetById(student.Id);
            if (existing == null) return null;
            existing.Name = student.Name;
            existing.Surname = student.Surname;
            existing.Age = student.Age;
            existing.Group = student.Group;
            return existing;
        }
    }
}
