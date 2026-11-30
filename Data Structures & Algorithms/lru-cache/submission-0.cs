public class LRUCache {
    private int capacity;
    private Dictionary<int, LinkedListNode<(int key, int value)>> cache;
    private LinkedList<(int key, int value)> list;

    public LRUCache(int capacity) {
        this.capacity = capacity;
        cache = new Dictionary<int, LinkedListNode<(int key, int value)>>();
        list = new LinkedList<(int key, int value)>();
    }
    
    public int Get(int key) {
        if(cache.ContainsKey(key))
        {
            var node = cache[key];

            list.Remove(node);
            list.AddLast(node);

            return node.Value.value;
        }

        return -1;
    }
    
    public void Put(int key, int value) {
        if(cache.ContainsKey(key))
        {
            var node = cache[key];
            node.Value = (key, value);

            list.Remove(node);
            list.AddLast(node);

            return;
        }

        if(cache.Count == capacity)
        {
            var oldest = list.First;

            cache.Remove(oldest.Value.key);
            list.RemoveFirst();
        }

        var newNode = list.AddLast((key, value));
        cache[key] = newNode;

    }
}
