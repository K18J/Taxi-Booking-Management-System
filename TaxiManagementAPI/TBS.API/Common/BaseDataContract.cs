namespace TBS.API
{
    public enum ResponseResultEnum
    {
        Success,
        Warning,
        Exception,
        ServiceFault
    }
    public class ResponseBase
    {
        public ResponseResultEnum ResponseResult { get; set; }
        public string? ResponseMsg { get; set; }

        public ResponseBase(string responseMsg, ResponseResultEnum responseResult)
        {
            ResponseMsg=responseMsg;
            ResponseResult = responseResult;
        }
    }
}