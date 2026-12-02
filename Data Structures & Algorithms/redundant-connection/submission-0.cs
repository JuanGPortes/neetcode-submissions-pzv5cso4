public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        int n = edges.Length;

        List<int>[] adj = new List<int>[n + 1];

        for(int i = 1; i <= n; i++){
            adj[i] = new List<int>();
        }

        foreach(int[] edge in edges){
            int u = edge[0];
            int v = edge[1];

            adj[u].Add(v);
            adj[v].Add(u);

            bool[] visited = new bool[n + 1];

            if(HasCycle(u, -1, adj, visited)){
                return edge;
            }
        }

        return Array.Empty<int>();
    }

    private bool HasCycle(int node, int parent, List<int>[] adj, bool[] visited){
        if(visited[node]){
            return true;
        }

        visited[node] = true;

        foreach(int neighbor in adj[node]){
            if(neighbor == parent){
                continue;
            }

            if(HasCycle(neighbor, node, adj, visited)){
                return true;
            }
        }

        return false;
    }
}
