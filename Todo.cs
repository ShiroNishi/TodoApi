namespace TodoApi
{
    public class Todo
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public bool IsComplete { get; set; }
        public string? Secret { get; set; }
        //Secret is data the app stores and uses internally, like an ID, but 
        //you don't want users to see or set

    }
}
