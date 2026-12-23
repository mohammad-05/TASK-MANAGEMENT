namespace TASK_MANAGEMENT.Models
{
    public class Lookup
    {
        public long Id { set; get; } // works as a primary key for the uniquness for each row (u can use a composite key of major code and minor code also)
        public int MajorCode { set; get; }
        public int MinorCode { set; get; }
        public string Name { set; get; } // type name 
    }
}
