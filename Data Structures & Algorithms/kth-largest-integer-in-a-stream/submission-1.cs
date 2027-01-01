public class KthLargest {

    private int _k;
    private PriorityQueue<int, int> _minHeap;

    public KthLargest(int k, int[] nums) {
        _k = k;
        _minHeap = new PriorityQueue<int, int>();

        foreach(int num in nums){
            _minHeap.Enqueue(num, num);

            if(_minHeap.Count > _k){
                _minHeap.Dequeue();
            }
        }
    }
    
    public int Add(int val) {
        _minHeap.Enqueue(val, val);

        if(_minHeap.Count > _k){
            _minHeap.Dequeue();
        }

        return _minHeap.Peek();
    }
}
