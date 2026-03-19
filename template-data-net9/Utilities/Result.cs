namespace template_data_net9.Utilities
{
    public class Result<Target>
    {
        public int Error { get; set; }
        public string Message { get; set; } = string.Empty;
        public Target? Values { get; set; }
    }

    public class ResultResponse
    {
        public static Result<Target> Error<Target>(string msg, Target res)
           => new() { Error = 1, Message = msg, Values = res };
        public static Result<Target> Ok<Target>(string msg, Target res)
            => new() { Error = 0, Message = msg, Values = res };
    }
}
