public class MyCalendar {

    private class TreeNode{
        private int start;
        private int end;
        private TreeNode right;
        private TreeNode left;

        public TreeNode(int startTime, int endTime){
            start = startTime;
            end = endTime;
            right = null;
            left = null;
        }

        public bool Insert(int startTime, int endTime){
            TreeNode current = this;

            while(true){
                if(startTime >= current.end){
                    if(current.right == null){
                        current.right = new TreeNode(startTime, endTime);
                        return true;
                    }
                    current = current.right;
                }
                else if(endTime <= current.start){
                    if(current.left == null){
                        current.left = new TreeNode(startTime, endTime);
                        return true;
                    }
                    current = current.left;
                }
                else{
                    return false;
                }
            }
        }
    }

    private TreeNode root;

    public MyCalendar() {
        root = null;
    }
    
    public bool Book(int startTime, int endTime) {
        if(root == null){
            root = new TreeNode(startTime, endTime);
            return true;
        }

        return root.Insert(startTime, endTime);
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */