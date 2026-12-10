public class MyLinkedList {

    private class ListNode{
        public int val;
        public ListNode next;
        public ListNode prev;

        public ListNode(int val, ListNode next = null, ListNode prev = null){
            this.val = val;
            this.next = next;
            this.prev = prev;
        }
    }

    private int length;
    private ListNode head;
    private ListNode tail;

    public MyLinkedList() {
        length = 0;
        head = new ListNode(-1);
        tail = new ListNode(-1);

        head.next = tail;
        tail.prev = head;
    }
    
    public int Get(int index) {
        if(index < 0 || index >= length){
            return -1;
        }

        ListNode current = GetNode(index);

        return current == null ? -1 : current.val;
    }
    
    public void AddAtHead(int val) {
        ListNode newNode = new ListNode(val);
        ListNode nextTemp = head.next;

        newNode.next = nextTemp;
        newNode.prev = head;

        head.next = newNode;
        nextTemp.prev = newNode;

        length++;
    }
    
    public void AddAtTail(int val) {
        ListNode newNode = new ListNode(val);
        ListNode prevTemp = tail.prev;

        newNode.next = tail;
        newNode.prev = prevTemp;

        prevTemp.next = newNode;
        tail.prev = newNode;

        length++;
    }
    
    public void AddAtIndex(int index, int val) {
        if(index > length){
            return;
        }

        if(index <= 0){
            AddAtHead(val);
            return;
        }

        if(index == length){
            AddAtTail(val);
            return;
        }

        ListNode newNode = new ListNode(val);
        ListNode currentNode = GetNode(index);
        ListNode prevTemp = currentNode.prev;

        newNode.prev = prevTemp;
        newNode.next = currentNode;

        prevTemp.next = newNode;
        currentNode.prev = newNode;

        length++;
    }
    
    public void DeleteAtIndex(int index) {
        if(index < 0 || index >= length){
            return;
        }

        ListNode currentNode = GetNode(index);
        ListNode prevTemp = currentNode.prev;
        ListNode nextTemp = currentNode.next;

        prevTemp.next = nextTemp;
        nextTemp.prev = prevTemp;

        length--;
    }

    private ListNode GetNode(int index){
        ListNode current = null;
        if(index * 2 < length){
            current = head.next;
            for(int i = 0; i < index; i++){
                current = current.next;
            }
        }
        else{
            current = tail.prev;
            for(int i = length - 1; i > index; i--){
                current = current.prev;
            }
        }

        return current;
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */