namespace RS.Utilities.BaseResponseModel.Error;
public interface IErrorResponse
{   //Errors that we need to show to the user

    public int StatusCode { get; set; }

    public List<string> Errors { get; set; }
    //Application specific errors
    //public List<string> APIErrors { get; set; }
    public int ErrorID { get; set; }
    public Exception OriginalException { get; set; }
    public bool IsSuccess { get; set; }
    public string CustomErrorMessage { get; set; }
}
