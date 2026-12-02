using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public IReadOnlyList<Error> Errors { get; set; }

        public Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Ok() => new(true, Array.Empty<Error>());
        public static Result Failure(Error error) => new(false, new[] { error });
        public static Result Failure(IReadOnlyList<Error> error) => new(false, error);

    }

    public class Result<TValue> : Result
    {
        private readonly TValue _value;// we made that to prevent set and allow get
        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("can not access failed value");
        public Result(TValue value) : base(true, Array.Empty<Error>())
        {
            _value = value;
        }
        public Result(Error error) : base(false, new[] { error })
        {
            _value = default!;
        }

        public Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            _value = default!;
        }

        public static Result<TValue> Ok(TValue value) => new(value);
        public static Result<TValue> Fail(Error error) => new(error);
        public static Result<TValue> Fail(IReadOnlyList<Error> errors) => new(errors);

    }
}
