using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Application
{
    public static class AddressMasquerader
    {

        public static List<User> HideAddress(List<User> users)
        {
            const int half = 2;
            const int optionalValue = 15;
            const string hidenCharacters = "*** ***";

            foreach (var user in users)
            {
                var halfLength = user.Address!.Length / half;
                var address = user.Address;


                if (halfLength < optionalValue)
                {
                    var firstHalf = address?.Substring(0, halfLength);
                    var newHideAddress = firstHalf + hidenCharacters;

                    user!.SetAddress(newHideAddress);
                }
                else
                {
                    var firstHalf = address?.Substring(0, optionalValue);
                    var newHideAddress = firstHalf + hidenCharacters;

                    user!.SetAddress(newHideAddress);
                }
            }

            return users;
        }
    }
}
