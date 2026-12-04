public class LRUCache {

    private class ListNode{
        public int Key;
        public int Val;
        public ListNode Next;
        public ListNode Prev;

        public ListNode(int key, int val, ListNode next = null, ListNode prev = null){
            Key = key;
            Val = val;
            Next = next;
            Prev = prev;
        } 
    }
    
    private int capacity;
    private int length;
    private int poolCapacity;
    private ListNode[] pool;
    private Dictionary<int, ListNode> cache;
    private ListNode tail;
    private ListNode head;

    public LRUCache(int capacity) {
        this.capacity = capacity;
        this.length = 0;
        this.poolCapacity = capacity + 2;
        pool = new ListNode[poolCapacity];
        cache = new Dictionary<int, ListNode>();

        pool[0] = new ListNode(-1,-1);
        pool[1] = new ListNode(-1,-1);

        tail = pool[0];
        head = pool[1];

        this.length = 2;

        head.Next = tail;
        tail.Prev = head;
    }

    private void Pop(ListNode node){
        ListNode prev = node.Prev;
        ListNode next = node.Next;

        prev.Next = next;
        next.Prev = prev;
    }

    private void PushAtHead(ListNode node){
        ListNode prev = tail.Prev;
        ListNode next = tail;

        node.Prev = prev;
        node.Next = next;

        prev.Next = node;
        next.Prev = node;
    }
    
    public int Get(int key) {
        if(cache.TryGetValue(key, out ListNode node)){
            Pop(node);
            PushAtHead(node);
            return node.Val;
        }

        return -1;
    }
    
    public void Put(int key, int value) {
        
        if(cache.TryGetValue(key, out ListNode node)){
            node.Val = value;
            Pop(node);
            PushAtHead(node);
            return;
        }
        
        ListNode oldNode = null;
        if(cache.Count >= capacity){
            oldNode = head.Next;
            Pop(oldNode);
            cache.Remove(oldNode.Key);
        }
        
        ListNode newNode = null;
        if(length < poolCapacity){
            pool[length] = new ListNode(key, value);
            newNode = pool[length];
            length++;
        }
        else{
            newNode = oldNode;
            newNode.Key = key;
            newNode.Val = value;
            Console.WriteLine(newNode.Key);
        }
        
        cache[key] = newNode;
        PushAtHead(newNode);
    }
}
