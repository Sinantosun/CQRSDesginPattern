namespace CQRSDesginPattern.CQRS.Queries.CategoryQueries
{
    public class GetCategoryByIdQuery
    {
        public int Id { get; set; }

        public GetCategoryByIdQuery(int ıd)
        {
            Id = ıd;
        }
    }
}
