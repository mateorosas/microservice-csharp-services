
namespace MassiveCustomCcc.Domain.Entities
{
    public class StatusProcessConsole
    {
        public bool State { get; set; }
        public string? Process { get; set; }
        public int InitHour { get; set; }
        public int EndHour { get; set; }


        public bool CanExecuted() => State;


        public bool IsRunTimeUp()
        {
            var currentHour = DateTime.Now.Hour;
            return currentHour >= InitHour && currentHour <= EndHour;
        }


        public bool IsValidExecutionRange()
        {
            var currentHour = DateTime.Now.Hour;
            return currentHour == InitHour && currentHour == EndHour;
        }
    }
}
