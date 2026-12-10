public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums == null || nums.Length == 0) return 0;

        int n = nums.Length;

        var uf = new UnionFind(n);
        var valueToIndex = new Dictionary<int, int>();

        for(int i = 0; i < n; i++){
            int currentNum = nums[i];

            if(valueToIndex.ContainsKey(currentNum)){
                continue;
            }

            valueToIndex[currentNum] = i;

            if(valueToIndex.TryGetValue(currentNum - 1, out int prevIndex)){
                uf.Union(i, prevIndex);
            }

            if(valueToIndex.TryGetValue(currentNum + 1, out int nextIndex)){
                uf.Union(i, nextIndex);
            }
        }

        return uf.MaxComponentSize;
    }

    private class UnionFind{
        private int[] _parent;
        private int[] _size;
        public int MaxComponentSize { get; private set; }

        public UnionFind(int n){
            _parent = new int[n];
            _size = new int[n];
            MaxComponentSize = n > 0 ? 1 : 0;

            for(int i = 0; i < n; i++){
                _parent[i] = i;
                _size[i] = 1;
            }
        }

        private int Find(int x){
            while(x != _parent[x]){
                _parent[x] = _parent[_parent[x]];
                x = _parent[x];
            }

            return x;
        }

        public bool Union(int x, int y){
            int rootX = Find(x);
            int rootY = Find(y);

            if(rootX == rootY){
                return false;
            }

            if(_size[rootX] < _size[rootY]){
                _parent[rootX] = rootY;
                _size[rootY] += _size[rootX];

                MaxComponentSize = Math.Max(MaxComponentSize, _size[rootY]);
            }
            else{
                _parent[rootY] = rootX;
                _size[rootX] += _size[rootY];

                MaxComponentSize = Math.Max(MaxComponentSize, _size[rootX]);
            }

            return true;
        }
    }
}
