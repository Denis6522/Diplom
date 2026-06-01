namespace Diplom.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int WorkerCount { get; set; }
        public string? Specialization { get; set; }

        public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
    }
}