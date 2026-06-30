class DuplicateFinder
{
    public static List<int> FindDuplicates(int[] arr)
    {
        HashSet<int> seen = new HashSet<int>();
        HashSet<int> duplicates = new HashSet<int>();

        foreach (int num in arr)
        {
            if (!seen.Add(num))
                duplicates.Add(num);
        }

        return duplicates.ToList();
    }
}