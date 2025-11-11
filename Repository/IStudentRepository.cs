using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;

namespace CourseApp.Repository.Interfaces
{
    public interface IStudentRepository
    {
        Student Create(Student student);
        Student Update(Student student);
        bool Delete(int id);
        Student GetById(int id);
        List<Student> GetByAge(int age);
        List<Student> GetByGroupId(int groupId);
        List<Student> GetAll();
        List<Student> SearchByNameOrSurname(string keyword);
    }
}

