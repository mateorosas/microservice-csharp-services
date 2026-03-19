using System.Globalization;

namespace MassiveCustomCcc.Domain.Entities
{
    public class User
    {
        public string Name{ get; set; }
        public string Phone { get; set; }
        public string ProcessId{ get; set; }
        public string Cai { get; set; }
        public string Address { get; set; }
        public string Deparment { get; set; }
        public string City { get; set; }
        public string Request { get; set; }
        public string Atis { get; set; }


        public void FormatName()
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            Name = textInfo.ToTitleCase(Name.ToLower());
        }

        public void SetAddress(string address)
        {
            Address = address;
        }

        public bool IsValidPhone()
        {
            var validLength = 9;
            return Phone is not null && Phone != string.Empty && Phone.Length > validLength;
        }

        public void ValidatePhone()
        {
            var validPhone = Phone.StartsWith("30") || Phone.StartsWith("31") || Phone.StartsWith("32")
                || Phone.StartsWith("33") || Phone.StartsWith("35");

            if (validPhone)
                Phone = "57" + Phone;

        }
    }
}
