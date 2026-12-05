using Gym.Management_System.Entities.Enums;

namespace Gym.Management_System.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate {  get; set; }
        public Specialties Specialties { get; set; }
    }
}
