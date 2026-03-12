namespace ECommerce.Helpers
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new();

        public static ServiceResult<T> Ok(T data)
        {
            return new ServiceResult<T>
            {
                Success = true,
                Data = data
            };
        }

        public static ServiceResult<T> Fail(params string[] errors)
        {
            return new ServiceResult<T>
            {
                Success = false,
                Errors = errors.ToList()
            };
        }
    }
}
