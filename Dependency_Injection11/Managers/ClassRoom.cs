using Dependency_Injection11.Services;

namespace Dependency_Injection11.Managers
{
    public class ClassRoom
    {
        private readonly ITeacher _teacher;

        // Constructor Injection
        public ClassRoom(ITeacher teacher)
        {
            _teacher = teacher;
        }

        public string GetTeacherInfo()
        {
            return _teacher.GetInfo();
        }
    }
}
