public class Solution {
    public List<List<string>> AccountsMerge(List<List<string>> accounts) {
        int n = accounts.Count;
        var uf = new UnionFind(n);
        
        var emailToAccount = new Dictionary<string, int>();

        for(int i = 0; i < n; i++){
            for(int j = 1; j < accounts[i].Count; j++){
                string email = accounts[i][j];

                if(emailToAccount.TryGetValue(email, out int prevAccountIndex)){
                    uf.Union(i, prevAccountIndex);
                }
                else{
                    emailToAccount[email] = i;
                }
            }
        }

        var emailGroups = new Dictionary<int, List<string>>();
        foreach(KeyValuePair<string, int> pair in emailToAccount){
            int accountIndex = pair.Value;
            string email = pair.Key;

            int leader = uf.Find(accountIndex);

            if(!emailGroups.TryGetValue(leader, out List<string> group)){
                group = new List<string>();
                emailGroups[leader] = group;
            }

            group.Add(email);
        }

        var result = new List<List<string>>();
        foreach(KeyValuePair<int, List<string>> pair in emailGroups){
            int leader = pair.Key;
            List<string> emails = pair.Value;

            emails.Sort(StringComparer.Ordinal);

            var mergedAccount = new List<string>(emails.Count + 1){
                accounts[leader][0]
            };
            mergedAccount.AddRange(emails);

            result.Add(mergedAccount);
        }

        return result;
    }

    private class UnionFind{
        private int[] _parent;
        private int[] _size;

        public UnionFind(int n){
            _parent = new int[n];
            _size = new int[n];

            for(int i = 0; i < n; i++){
                _parent[i] = i;
                _size[i] = 1;
            }
        }

        public int Find(int u){
            int node = u;

            while(node != _parent[node]){
                _parent[node] = _parent[_parent[node]];
                node = _parent[node];
            }

            return node;
        }

        public bool Union(int u, int v){
            int rootU = Find(u);
            int rootV = Find(v);

            if(rootU == rootV){
                return false;
            }

            if(_size[rootU] < _size[rootV]){
                _parent[rootU] = rootV;
                _size[rootV] += rootU;
            }
            else{
                _parent[rootV] = rootU;
                _size[rootU] += rootV;
            }

            return true;
        }
    }
}