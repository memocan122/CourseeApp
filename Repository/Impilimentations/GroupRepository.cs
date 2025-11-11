using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CourseApp.Domain.Entities;
using CourseApp.Repository.Interfaces;

namespace CourseApp.Repository.Implementations
{
    public class GroupRepository : IGroupRepository
    {
        private readonly List<Group> _groups = new();
        private int _counter = 1;

        public Group Create(Group group)
        {
            group.Id = _counter++;
            _groups.Add(group);
            return group;
        }

        public bool Delete(int id)
        {
            var group = GetById(id);
            if (group == null) return false;
            _groups.Remove(group);
            return true;
        }

        public List<Group> GetAll() => _groups;

        public Group GetById(int id) => _groups.FirstOrDefault(x => x.Id == id);

        public List<Group> GetByTeacher(string teacher) =>
            _groups.Where(x => x.Teacher.Equals(teacher, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Group> GetByRoom(string room) =>
            _groups.Where(x => x.Room.Equals(room, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Group> SearchByName(string name) =>
            _groups.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public Group Update(Group group)
        {
            var existing = GetById(group.Id);
            if (existing == null) return null;
            existing.Name = group.Name;
            existing.Teacher = group.Teacher;
            existing.Room = group.Room;
            return existing;
        }
    }
}
