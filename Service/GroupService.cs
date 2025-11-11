using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;
using CourseApp.Repository.Interfaces;

namespace CourseApp.Service
{
    public class GroupService
    {
        private readonly IGroupRepository _groupRepo;

        public GroupService(IGroupRepository groupRepo)
        {
            _groupRepo = groupRepo;
        }

        public Group Create(string name, string teacher, string room)
        {
            var group = new Group { Name = name, Teacher = teacher, Room = room };
            return _groupRepo.Create(group);
        }

        public Group Update(int id, string name, string teacher, string room)
        {
            var group = new Group { Id = id, Name = name, Teacher = teacher, Room = room };
            return _groupRepo.Update(group);
        }

        public bool Delete(int id) => _groupRepo.Delete(id);
        public Group GetById(int id) => _groupRepo.GetById(id);
        public List<Group> GetAll() => _groupRepo.GetAll();
        public List<Group> GetByTeacher(string teacher) => _groupRepo.GetByTeacher(teacher);
        public List<Group> GetByRoom(string room) => _groupRepo.GetByRoom(room);
        public List<Group> SearchByName(string name) => _groupRepo.SearchByName(name);
    }
}

