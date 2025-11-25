//namespace ABC_COMPANY_API.Test
//{
//    public class Middle_wares
//    {
//        private readonly RequestDelegate _request;

//        public Middle_wares(RequestDelegate request)
//        {
//            _request = request;
//        }

//        public async Task Invoke(HttpContext context)
//        {
//            if (context.Request.IsHttps && context.Request.Host.Value == "localhost:7268")
//            {
//                Console.WriteLine("Request came from https://localhost:7268/");

//                context.Response.Redirect("https://localhost:7051/home", permanent: true);
//                return;
//            }
//        }
//    }
//}
