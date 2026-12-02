using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
                   // special code for bussiness
    public record Error (string code , string Description , ErrorType ErrorType)
    {
        public static Error Failure(string code = "General.Failure", string Description = "General Failure occured")
            => new(code, Description, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string Description = "General Validation occured")
            => new(code, Description, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string Description = "General NotFound occured")
            => new(code, Description, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string Description = "General Conflict occured")
            => new(code, Description, ErrorType.Conflict);
        public static Error Unauthorized(string code = "General.Unauthorized", string Description = "General Unauthorized occured")
            => new(code, Description, ErrorType.Unauthorized);
        public static Error Forbidden(string code = "General.Forbidden", string Description = "General Forbidden occured")
            => new(code, Description, ErrorType.Forbidden);
        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string Description = "General InvalidCredentials occured")
            => new(code, Description, ErrorType.InvalidCredentials);

    }
    public enum ErrorType
    {
        Failure = 0,
        Validation ,
        NotFound ,
        Conflict,
        Unauthorized,
        Forbidden,
        InvalidCredentials
    }
}
