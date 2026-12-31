namespace Application.Core
{
    public class PagedList<T, TCursor>
    {
        public required List<T> Items { get; set; }
        public required TCursor NextCursor { get; set; }
    }
}
