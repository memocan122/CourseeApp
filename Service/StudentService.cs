using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;
using CourseApp.Repository.Interfaces;

namespace CourseApp.Service
{
    public class StudentService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IGroupRepository _groupRepo;

        public StudentService(IStudentRepository studentRepo, IGroupRepository groupRepo)
        {
            _studentRepo = studentRepo;
            _groupRepo = groupRepo;
        }

        public Student Create(string name, string surname, int age, int groupId)
        {
            var group = _groupRepo.GetById(groupId);
            if (group == null) throw new Exception("Group not found");
            var student = new Student { Name = name, Surname = surname, Age = age, Group = group };
            return _studentRepo.Create(student);
        }

        public Student Update(int id, string name, string surname, int age, int groupId)
        {
            var group = _groupRepo.GetById(groupId);
            if (group == null) throw new Exception("Group not found");
            var student = new Student { Id = id, Name = name, Surname = surname, Age = age, Group = group };
            return _studentRepo.Update(student);
        }

        public bool Delete(int id) => _studentRepo.Delete(id);
        public Student GetById(int id) => _studentRepo.GetById(id);
        public List<Student> GetAll() => _studentRepo.GetAll();
        public List<Student> GetByAge(int age) => _studentRepo.GetByAge(age);
        public List<Student> GetByGroupId(int groupId) => _studentRepo.GetByGroupId(groupId);
        public List<Student> Search(string keyword) => _studentRepo.SearchByNameOrSurname(keyword);
    }
}

