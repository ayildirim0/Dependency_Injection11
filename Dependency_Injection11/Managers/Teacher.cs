using Dependency_Injection11.Services;

namespace Dependency_Injection11.Managers
{
    public class Teacher : ITeacher
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Teacher()
        {
            FirstName = "Ahmet";
            LastName = "Yılmaz";
        }

        public string GetInfo()
        {
            return $"Öğretmen: {FirstName} {LastName}";
        }
    }
}
