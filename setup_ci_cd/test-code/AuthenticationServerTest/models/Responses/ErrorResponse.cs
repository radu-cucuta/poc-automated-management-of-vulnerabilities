namespace AuthenticationServerTest.models.Responses
{
    public class ErrorResponse
    {
        public enum Code
        {
            UNKNOWN = -1,
            DUPLICATE_EMAIL,
            DUPLICATE_USERNAME,
            PASSWORDS_UNMATCH,
            INVALID_REFRESH_TOKEN,
            NOT_FOUND_REFRESH_TOKEN_DB,
            NOT_FOUND_USER_OF_REFRESH_TOKEN_DB,
        }
        public IEnumerable<string> ErrorMessages { get; set; }
        public Code code { get; set; }
        public ErrorResponse(Code _code, string ErrorMessage)
        {
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            ErrorMessages = new List<string>() { ErrorMessage };
            code = _code;
            switch (1)
            {
                case 0:
                    //   DoSomething();
                    break;
                default: // default clause should be the first or last one
                         //   Error();
                    break;
                case 1:
                    //   DoSomethingElse();
                    break;
            }
            switch (0)
            {
                case 0:
                    //   DoSomething();
                    break;
                default: // default clause should be the first or last one
                         //   Error();
                    break;
                case 1:
                    //   DoSomethingElse();
                    break;
            }
            int a = 3;
            a = +10;
        }

        public ErrorResponse(Code _code, IEnumerable<string> errorMessages)
        {
            ErrorMessages = errorMessages;
            code = _code;
        }
    }
}
