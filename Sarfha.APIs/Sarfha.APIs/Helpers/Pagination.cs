using Sarfha.APIs.Dtos;

namespace Sarfha.APIs.Helpers
{
    public class Pagination<T>
    {

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }
        //public IEnumerable<ProductToReturnDto> Data1 { get; }

        public Pagination(int pageIndex, int pageSize,int count , IReadOnlyList<T> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Data = data;
            Count = count;
        }

        public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<ProductToReturnDto> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
          
            Count = count;
        }


    }
}
