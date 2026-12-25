public class MyCalendar {

    private readonly List<int[]> _events;

    public MyCalendar() {
        _events = new List<int[]>();
    }
    
    public bool Book(int startTime, int endTime) {
        foreach(int[] existingEvent in _events){
            int existingStart = existingEvent[0];
            int existingEnd = existingEvent[1];

            if(startTime < existingEnd && existingStart < endTime){
                return false;
            }
        }

        _events.Add(new int[] { startTime, endTime });
        return true;
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */