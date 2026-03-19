using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Application
{
    public static class PhoneValidator
    {
        public static List<User> Validate(List<User> users)
        {
            foreach (var user in users)
            {
                user.ValidatePhone();
            }

            return users;
        }
    }
}
