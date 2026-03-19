using MassiveCustomCcc.Application.Interfaces;
using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace MassiveCustomCcc.Application
{
    public class AddressValidator : IAddressValidator
    {
        private readonly IAddressReader _addressReader;

        private readonly Dictionary<string, string> _principals = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _cardinalPoints = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _detailsPlaca = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _numberSign = new Dictionary<string, string>();

        public AddressValidator(IAddressReader addressReader)
        {
            _addressReader = addressReader;

            _principals = new Dictionary<string, string>
            {
                {"AC", "Avenida Calle"},
                {"AV", "Avenida"},
                {"CL", "Calle"},
                {"DG", "Diagonal"},
                {"KR", "Carrera"},
                {"TV", "Transversal"},
                {"BRR", "Barrio" },
                {"CDE", "Ciudadela" },
                {"CJR", "Conjunto Residencial" },
                {"URB", "Urbanización" },
            };

            _cardinalPoints = new Dictionary<string, string>
            {
                {"|s", "SUR"},
                {"|n", "NORTE"},
                {"|o", "OESTE"},
                {"|e", "ESTE"}
            };

            _numberSign = new Dictionary<string, string>
            {
                {"|Avenida Calle", "|#"},
                {"|Avenida", "|#"},
                {"|Calle", "|#"},
                {"|Diagonal", "|#"},
                {"|Carrera", "|#"},
                {"|Transversal", "|#"},
                {"|BR", "|#"},
                {"|CD", "|#"},
                {"|CJ", "|#"},
                {"|UR", "|#"},
            };

            _detailsPlaca = new Dictionary<string, string>
            {
                {"APT", "Apto"},
                {"BQU", "Bloque"},
                {"CAS", "Casa"},
                {"ENT", "Entrada"},
                {"INT", "Interior"},
                {"LCA", "Local"},
                {"MZA", "Manzana"},
                {"OFI", "Oficina"},
                {"PIS", "Piso"},
                {"TOR", "Torre"}
            };

        }


        public async Task<List<User>> ApplyFilter(List<User> users)
        {
            var newStreets = HomologatePrincipals(users, _principals);
            var newCardinal = HomologatePrincipals(newStreets, _cardinalPoints);
            var newDetailsPlaca = HomologatePrincipals(newCardinal, _detailsPlaca);
            var newNumberSign = HomologatePrincipals(newDetailsPlaca, _numberSign);
            var newDuplicateAddress = DuplicateDataAddress(newNumberSign);
            var newRemoveBrackets = RemoveBracketsData(newDuplicateAddress);

            var newDicAtisCode = await GetAtisCode();

            var newAtisName = ReplaceCodeAtis(newRemoveBrackets, newDicAtisCode);
            return newAtisName;
        }


        private static List<User> HomologatePrincipals(List<User> users, Dictionary<string, string> dic)
        {

            foreach (var user in users)
            {
                var address = "No valid Address";

                foreach (var i in dic)
                {
                    var oldAddress = user.Address;
                    var newAddress = oldAddress?.Replace(i.Key, i.Value);
                    user.SetAddress(newAddress!);
                }

                if (user.Address == null)
                    user.SetAddress(address);
            }

            return users;
        }


        private static string RemoveFinalDuplicates(string input)
        {
            var words = input.Split(' ');
            var seen = new HashSet<string>();
            var result = new List<string>();

            for (int i = words.Length - 1; i >= 0; i--)
            {
                if (!seen.Contains(words[i]))
                {
                    result.Insert(0, words[i]);
                    seen.Add(words[i]);
                }
            }

            return string.Join(" ", result);
        }

        private static List<User> DuplicateDataAddress(List<User> users)
        {
            foreach (var user in users)
            {
                var val = user.Address;
                var spl = val?.Split('|');
                var le = spl!.Length;
                var du = spl[le - 1].Trim();

                var cleanedText = RemoveFinalDuplicates(du);

                spl[le - 1] = cleanedText;
                var address = string.Join("|", spl).Trim();
                user.SetAddress(address);
            }

            return users;
        }


        private static List<User> RemoveBracketsData(List<User> users)
        {
            var timeout = TimeSpan.FromMilliseconds(500);
            foreach (var user in users)
            {
                var cell = user.Address;
                var pattern = @"\s*\(.*?\)";
                var replacement = "";
                var result = Regex.Replace(cell!, pattern, replacement, RegexOptions.None, timeout).Trim();

                var address = result;
                user.SetAddress(address);

            }

            return users;
        }

        private async Task<Dictionary<string, string>> GetAtisCode()
        {
            var dicAtis = await _addressReader.GetCodes();
            var newDicAtis = new Dictionary<string, string>();

            foreach (var kvp in dicAtis)
            {
                newDicAtis[kvp.Key] = ToCapitalCase(kvp.Value);
            }

            return newDicAtis;
        }

        private static string ToCapitalCase(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var words = text.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
                }
            }
            return string.Join(" ", words);
        }

        private static List<User> RemovePipe(List<User> users)
        {
            var timeout = TimeSpan.FromMilliseconds(500);
            foreach (var user in users)
            {
                var cell = user.Address;
                var pattern = @"\|";
                var replacement = "";
                var result = Regex.Replace(cell!, pattern, replacement, RegexOptions.None, timeout).Trim();

                var address = result;
                user.SetAddress(address);
            }

            return users;
        }

        private static List<User> ReplaceCodeAtis(List<User> users, Dictionary<string, string> dicAtis)
        {
            var usersWithoutPipe = RemovePipe(users);
            const string patternToUse = @"\b\d{5,6}\b";
            var timeout = TimeSpan.FromMilliseconds(500);

            foreach (var user in usersWithoutPipe)
            {
                var cell = user.Address;

                // Validar que cell no sea nulo o vacío
                if (string.IsNullOrEmpty(cell))
                {
                    continue;
                }

                var matchCount = new Dictionary<string, int>();

                var result = Regex.Replace(cell, patternToUse, match =>
                {
                    var matchValue = match.Value;

                    if (!matchCount.TryGetValue(matchValue, out var count))
                    {
                        count = 0;
                    }

                    matchCount[matchValue] = count + 1;

                    if (matchCount[matchValue] == 1)
                    {
                        // Convertir el string capturado a int para buscar en el diccionario
                        if (dicAtis.TryGetValue(matchValue, out var dicAtisName))
                        {
                            return dicAtisName;
                        }
                        return matchValue;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }, RegexOptions.None, timeout);

                user.SetAddress(result);
            }

            return usersWithoutPipe;
        }
    }
}
