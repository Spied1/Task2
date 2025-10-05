namespace WebApplication1.Services
{
    public class CombinationService
    {
        private List<string> GetLettersData(List<int> array)
        {
            List<string> result = [];
            for (int i = 0; i < array.Count(); i++)
            {
                for (int j = 1; j <= array[i]; j++)
                {
                    string comb = ((char)(i + 65)).ToString() + j;
                    result.Add(comb);
                }
            }

            return result;
        }

        public List<List<string>> GetCombinations(List<int> numbers, int length)
        {
            var result = new List<List<string>>();
            List<string> combinations = GetLettersData(numbers);

            Assemble(combinations, length, 0, new List<string>(), result);
            return result;
        }

        private void Assemble(List<string> items, int length, int start, List<string> current, List<List<string>> result)
        {
            if (current.Count == length)
            {
                result.Add(new List<string>(current));
                return;
            }

            for (int i = start; i < items.Count; i++)
            {
                if (HasSamePrefix(current, items[i]))
                    continue;

                current.Add(items[i]);
                Assemble(items, length, i + 1, current, result);
                current.RemoveAt(current.Count - 1);
            }
        }

        private bool HasSamePrefix(List<string> current, string candidate)
        {
            foreach (var item in current)
            {
                if (item[0] == candidate[0])
                    return true;
            }
            return false;
        }
    }
}
