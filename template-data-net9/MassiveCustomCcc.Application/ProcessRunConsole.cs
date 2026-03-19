using MassiveCustomCcc.Application.Interfaces;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace MassiveCustomCcc.Application
{
    public class ProcessRunConsole : IProcessRunConsoleOrch
    {
        private readonly ILogger<ProcessRunConsole> _logger;
        private readonly IUserFileReader _userFileReader;
        private readonly ICommunicationReader _communicationReader;
        private readonly IAddressValidator _addressValidator;
        private readonly IApiEva _apiEva;
        private readonly ICommunicationWriter _communicationWriter;

        public ProcessRunConsole(
            ILogger<ProcessRunConsole> logger,
            IUserFileReader userFileReader,
            ICommunicationReader communicationReader,
            IAddressValidator addressValidator,
            IApiEva apiEva,
            ICommunicationWriter communicationWriter)
        {
            _logger = logger;
            _userFileReader = userFileReader;
            _communicationReader = communicationReader;
            _addressValidator = addressValidator;
            _apiEva = apiEva;
            _communicationWriter = communicationWriter;
        }

        public async Task StartConsoleAsync()
        {
            var users = (await _userFileReader.ReadUsersAsync()).ToList();
            _logger.LogInformation("Users loaded from file: {Count}", users.Count);

            var notifiedPhones = await _communicationReader.PhoneNumbersNotified(days: 30);
            var notifiedSet = new HashSet<string>(notifiedPhones, StringComparer.OrdinalIgnoreCase);

            var pendingUsers = users.Where(u => !notifiedSet.Contains(u.Phone)).ToList();
            _logger.LogInformation("Users pending after phone filter: {Count}", pendingUsers.Count);

            var validUsers = await _addressValidator.ApplyFilter(pendingUsers);
            _logger.LogInformation("Users with valid address: {Count}", validUsers.Count);

            var validPhones = PhoneValidator.Validate(validUsers);
            _logger.LogInformation("Users with valid phones: {Count}", validPhones.Count);

            var masqueradedAddress = AddressMasquerader.HideAddress(validPhones);
            _logger.LogInformation("Users with masqueraded address: {Count}", masqueradedAddress.Count);

            var notifications = await _apiEva.SendNotifications(masqueradedAddress);
            _logger.LogInformation("Notifications sent: {Count}", notifications.Count);

            await _communicationWriter.SavedNotifiedUsers(notifications);
            _logger.LogInformation("Notifications stored successfully");
        }
    }
}
