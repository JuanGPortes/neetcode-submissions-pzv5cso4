public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        int n = edges.Length;

        int[] parent = new int[n + 1];
        int[] size = new int[n + 1];

        for(int i = 1; i <= n; i++){
            parent[i] = i;
            size[i] = 1;
        }

        foreach(int[] edge in edges){
            if(!Union(edge[0], edge[1], parent, size)){
                return edge;
            }
        }

        return Array.Empty<int>();
    }

    private int Find(int u, int[] parent){
        int node = u;
        while(node != parent[node]){
            parent[node] = parent[parent[node]];
            node = parent[node];
        }

        return node;
    }

    private bool Union(int u, int v, int[] parent, int[] size){
        int rootU = Find(u, parent);
        int rootV = Find(v, parent);

        if(rootU == rootV){
            return false;
        }

        if(size[rootU] >= size[rootV]){
            parent[rootV] = rootU;
            size[rootU] += size[rootV];
        }
        else{
            parent[rootU] = rootV;
            size[rootV] += size[rootU];
        }

        return true;
    }
}
