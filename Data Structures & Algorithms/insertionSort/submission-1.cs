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
            for(int j = i; j > 0; j--){
                if(pairs[j].Key < pairs[j - 1].Key){
                    Swap(pairs, j, j - 1);
                }
                else{
                    break;
                }
            }
            result.Add(new List<Pair>(pairs));
        }

        return result;
    }

    private void Swap(List<Pair> pairs, int i, int j){
        Pair temp = pairs[j];
        pairs[j] = pairs[i];
        pairs[i] = temp;
    }
}
