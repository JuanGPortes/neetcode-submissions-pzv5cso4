// Definition for a pair
// public class Pair {
//     public int Key;
//     public string Value;
//
//     public Pair(int key, string value) {
//         Key = key;
//         Value = value;
//     }
// }
public class Solution {
    public List<List<Pair>> InsertionSort(List<Pair> pairs) {
        var result = new List<List<Pair>>();
        int n = pairs.Count;

        for(int i = 0; i < n; i++){
            Pair current = pairs[i];
            int j = i - 1;

            while(j >= 0 && pairs[j].Key > current.Key){
                pairs[j + 1] = pairs[j];
                j--;
            }

            pairs[j + 1] = current;

            result.Add(new List<Pair>(pairs));
        }

        return result;
    }
}
