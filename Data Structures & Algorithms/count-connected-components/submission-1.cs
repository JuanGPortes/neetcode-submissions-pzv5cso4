public class Solution {
    public int CountComponents(int n, int[][] edges) {
        if(n <= 0){
            return n;
        }

        if(edges == null || edges.Length == 0){
            return n;
        }

        List<int>[] adj = new List<int>[n];
        for(int i = 0; i < adj.Length; i++){
            adj[i] = new List<int>();
        }

        foreach(int[] edge in edges){
            int u = edge[0];
            int v = edge[1];

            adj[u].Add(v);
            adj[v].Add(u);
        }

        int components = 0;
        bool[] visited = new bool[n];
        for(int node = 0; node < n; node++){
            if(!visited[node]){
                Dfs(node, adj, visited);
                components++;
            }
        }

        return components;
    }

    private void Dfs(int currentNode, List<int>[] adj, bool[] visited){
        visited[currentNode] = true;

        foreach(int nei in adj[currentNode]){
            if(!visited[nei]){
                Dfs(nei, adj, visited);
            }
        }
    }
}
