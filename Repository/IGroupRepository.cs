using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;

namespace CourseApp.Repository.Interfaces
{
    public interface IGroupRepository
    {
        Group Create(Group group);
        Group Update(Group group);
        bool Delete(int id);
        Group GetById(int id);
        List<Group> GetAll();
        List<Group> GetByTeacher(string teacher);
        List<Group> GetByRoom(string room);
        List<Group> SearchByName(string name);
    }
}
