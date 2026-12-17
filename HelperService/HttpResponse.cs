namespace MVC_WebApp.HelperService
{
    public class HttpResponse<G>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public G Data { get; set; }
        public bool Success { get; set; }
    }
}
