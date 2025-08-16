namespace TaskTracker.Api.Models
{
    public class TaskItem
    {
        public int Id { get; set; }            // otomatik verilecek
        public string Title { get; set; } = ""; // görev başlığı
        public bool IsDone { get; set; }       // tamamlandı mı?
    }
}
