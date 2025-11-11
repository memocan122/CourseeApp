using CourseApp.Repository.Implementations;
using CourseApp.Service;
using CourseApp.Domain.Entities;
using System.Media;

public class Program
{
    private static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.White;

        var groupRepo = new GroupRepository();
        var studentRepo = new StudentRepository();

        var groupService = new GroupService(groupRepo);
        var studentService = new StudentService(studentRepo, groupRepo);

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║              COURSE APPLICATION            ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ 1 - Create Group                           ║");
            Console.WriteLine("║ 2 - Update Group                           ║");
            Console.WriteLine("║ 3 - Delete Group                           ║");
            Console.WriteLine("║ 4 - Get Group by Id                        ║");
            Console.WriteLine("║ 5 - Get Groups by Teacher                  ║");
            Console.WriteLine("║ 6 - Get Groups by Room                     ║");
            Console.WriteLine("║ 7 - Get All Groups                         ║");
            Console.WriteLine("║ 8 - Create Student                         ║");
            Console.WriteLine("║ 9 - Update Student                         ║");
            Console.WriteLine("║ 10 - Get Student by Id                     ║");
            Console.WriteLine("║ 11 - Delete Student                        ║");
            Console.WriteLine("║ 12 - Get Students by Age                   ║");
            Console.WriteLine("║ 13 - Get Students by Group Id              ║");
            Console.WriteLine("║ 14 - Search Groups by Name                 ║");
            Console.WriteLine("║ 15 - Search Students by Name or Surname    ║");
            Console.WriteLine("║ 0 - Exit                                   ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.Write("Choose: ");

            var input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Xeta: Daxil etdiyin deyer reqem olmalidir!");
                SoundHelper.Error();
                Console.ForegroundColor = ConsoleColor.White;
                continue;
            }

            if (choice < 0 || choice > 15)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Xeta: Bu nomreye uygun secim yoxdur!");
                SoundHelper.Error();
                Console.ForegroundColor = ConsoleColor.White;
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Name: ");
                        var gname = Console.ReadLine();
                        Console.Write("Teacher: ");
                        var gteacher = Console.ReadLine();
                        Console.Write("Room: ");
                        var groom = Console.ReadLine();
                        ShowLoading("Group yaradilir");
                        var newGroup = groupService.Create(gname, gteacher, groom);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($" Group yaradildi: {newGroup.Id} - {newGroup.Name}");
                        SoundHelper.Success();
                        break;

                    case 2:
                        Console.Write("Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int gid))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        Console.Write("New Name: ");
                        var newName = Console.ReadLine();
                        Console.Write("New Teacher: ");
                        var newTeacher = Console.ReadLine();
                        Console.Write("New Room: ");
                        var newRoom = Console.ReadLine();
                        ShowLoading("Yenilenir");
                        var updatedGroup = groupService.Update(gid, newName, newTeacher, newRoom);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($" Updated Group: {updatedGroup.Id} - {updatedGroup.Name}");
                        SoundHelper.Success();
                        break;

                    case 3:
                        Console.Write("Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int gidDel))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Silinir");
                        groupService.Delete(gidDel);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(" Group silindi.");
                        SoundHelper.Done();
                        break;

                    case 4:
                        Console.Write("Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int gid2))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Axtarilir");
                        var found = groupService.GetById(gid2);
                        if (found == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine(" Bele group tapilmadi.");
                            SoundHelper.Info();
                        }
                        else
                        {
                            TableHelper.ShowGroups(new List<Group> { found });
                            SoundHelper.Success();
                        }
                        break;

                    case 5:
                        Console.Write("Teacher: ");
                        var teacher = Console.ReadLine();
                        ShowLoading("Axtarilir");
                        var groupsByTeacher = groupService.GetByTeacher(teacher);
                        TableHelper.ShowGroups(groupsByTeacher);
                        SoundHelper.Success();
                        break;

                    case 6:
                        Console.Write("Room: ");
                        var room = Console.ReadLine();
                        ShowLoading("Axtarilir");
                        var groupsByRoom = groupService.GetByRoom(room);
                        TableHelper.ShowGroups(groupsByRoom);
                        SoundHelper.Success();
                        break;

                    case 7:
                        ShowLoading("Yuklenir");
                        var allGroups = groupService.GetAll();
                        TableHelper.ShowGroups(allGroups);
                        SoundHelper.Success();
                        break;

                    case 8:
                        Console.Write("Name: ");
                        var sname = Console.ReadLine();
                        Console.Write("Surname: ");
                        var ssurname = Console.ReadLine();
                        Console.Write("Age: ");
                        if (!int.TryParse(Console.ReadLine(), out int sage))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Yas reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        Console.Write("Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int sgid))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Group Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Telebe yaradilir");
                        var newStudent = studentService.Create(sname, ssurname, sage, sgid);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($" Student created: {newStudent.Id} - {newStudent.Name} {newStudent.Surname}");
                        SoundHelper.Success();
                        break;

                    case 9:
                        Console.Write("Student Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int sid))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Student Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        Console.Write("New Name: ");
                        var ns = Console.ReadLine();
                        Console.Write("New Surname: ");
                        var nss = Console.ReadLine();
                        Console.Write("New Age: ");
                        if (!int.TryParse(Console.ReadLine(), out int nage))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Yas reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        Console.Write("New Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int ngid))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Group Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Telebe yenilenir");
                        var updatedStudent = studentService.Update(sid, ns, nss, nage, ngid);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($" Updated Student: {updatedStudent.Id} - {updatedStudent.Name} {updatedStudent.Surname}");
                        SoundHelper.Success();
                        break;

                    case 10:
                        Console.Write("Student Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int sid2))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Axtarilir");
                        var stud = studentService.GetById(sid2);
                        if (stud == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine(" Bele telebe tapilmadi.");
                            SoundHelper.Info();
                        }
                        else
                        {
                            TableHelper.ShowStudents(new List<Student> { stud });
                            SoundHelper.Success();
                        }
                        break;

                    case 11:
                        Console.Write("Student Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int sidDel))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Silinir");
                        studentService.Delete(sidDel);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(" Student silindi.");
                        SoundHelper.Done();
                        break;

                    case 12:
                        Console.Write("Age: ");
                        if (!int.TryParse(Console.ReadLine(), out int age))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Yas reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Axtarilir");
                        var studentsByAge = studentService.GetByAge(age);
                        TableHelper.ShowStudents(studentsByAge);
                        SoundHelper.Success();
                        break;

                    case 13:
                        Console.Write("Group Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int gid3))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Xeta: Group Id reqem olmalidir!");
                            SoundHelper.Error();
                            break;
                        }
                        ShowLoading("Axtarilir");
                        var byGroup = studentService.GetByGroupId(gid3);
                        TableHelper.ShowStudents(byGroup);
                        SoundHelper.Success();
                        break;

                    case 14:
                        Console.Write("Keyword: ");
                        var key = Console.ReadLine();
                        ShowLoading("Axtarilir");
                        var groupsFound = groupService.SearchByName(key);
                        TableHelper.ShowGroups(groupsFound);
                        SoundHelper.Success();
                        break;

                    case 15:
                        Console.Write("Keyword: ");
                        var kw = Console.ReadLine();
                        ShowLoading("Axtarilir");
                        var list = studentService.Search(kw);
                        TableHelper.ShowStudents(list);
                        SoundHelper.Success();
                        break;

                    case 0:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(" Sag ol qaqa, proqram baglanir...");
                        SoundHelper.Done();
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" Xeta: {ex.Message}");
                SoundHelper.Error();
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }

    public class SoundHelper
    {
        public static void Success() => Console.Beep(800, 200);
        public static void Error() => Console.Beep(200, 400);
        public static void Info() => Console.Beep(600, 150);
        public static void Done()
        {
            Console.Beep(500, 300);
            Console.Beep(700, 200);
        }
    }

    static void ShowLoading(string message = "Yazilir")
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{message}");
        for (int i = 0; i < 3; i++)
        {
            Thread.Sleep(300);
            Console.Write(".");
        }
        Console.WriteLine();
        Console.ResetColor();
    }
}

static class TableHelper
{
    public static void ShowGroups(List<Group> groups)
    {
        if (groups == null || groups.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" Hec bir group tapilmadi.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════╦════════════════╦════════════════╦════════════╗");
        Console.WriteLine("║ ID ║ Name           ║ Teacher        ║ Room       ║");
        Console.WriteLine("╠════╬════════════════╬════════════════╬════════════╣");

        foreach (var g in groups)
        {
            Console.WriteLine($"║ {g.Id,-2} ║ {g.Name,-14} ║ {g.Teacher,-14} ║ {g.Room,-10} ║");
        }

        Console.WriteLine("╚════╩════════════════╩════════════════╩════════════╝");
        Console.ResetColor();
    }

    public static void ShowStudents(List<Student> students)
    {
        if (students == null || students.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" Hec bir telebe tapilmadi.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════╦════════════════╦════════════════╦═════╦════════════════╗");
        Console.WriteLine("║ ID ║ Name           ║ Surname        ║ Age ║ Group           ║");
        Console.WriteLine("╠════╬════════════════╬════════════════╬═════╬════════════════╣");

        foreach (var s in students)
        {
            string groupName = s.Group?.Name ?? "N/A";
            Console.WriteLine($"║ {s.Id,-2} ║ {s.Name,-14} ║ {s.Surname,-14} ║ {s.Age,-3} ║ {groupName,-14} ║");
        }

        Console.WriteLine("╚════╩════════════════╩════════════════╩═════╩════════════════╝");
        Console.ResetColor();
    }
}
