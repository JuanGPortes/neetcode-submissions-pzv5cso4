public class Solution {
    public int CountComponents(int n, int[][] edges) {
        if(edges == null || edges.Length == 0){
            return n;
        }

        var uf = new UnionFind(n);

        foreach(int[] edge in edges){
            uf.Union(edge[0], edge[1]);
        }

        return uf.NumberOfComponents();
    }

    private class UnionFind{
        private int[] _parent;
        private int[] _size;
        private int _components;

        public UnionFind(int n){
            _parent = new int[n];
            _size = new int[n];
            _components = n;

            for(int i = 0; i < n; i++){
                _parent[i] = i;
                _size[i] = 1;
            }
        }

        public int Find(int x){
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
            }
            else{
                _parent[rootY] = rootX;
                _size[rootX] += _size[rootY];
            }

            _components--;

            return true;
        }

        public int NumberOfComponents(){
            return _components;            
        }
    }
}
