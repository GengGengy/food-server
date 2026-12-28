using System.Net;

namespace food.Domain.Exceptions
{
    public sealed class KnowException : Exception
    {
        public int HttpStatus { get; }

        /// <summary>
        /// 已知异常
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="details"></param>
        public KnowException(HttpStatusCode httpStatus, string message)
            : base(message)
        {
            HttpStatus = (int)httpStatus;
        }

        /// <summary>
        /// 已知异常
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="details"></param>
        public KnowException(HttpStatusCode httpStatus)
            : base()
        {
            HttpStatus = (int)httpStatus;
        }

        /// <summary>
        /// 已知异常
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="details"></param>
        public KnowException(string message)
            : base(message)
        {
            HttpStatus = (int)HttpStatusCode.BadRequest;
        }

        /// <summary>
        /// 已知异常，保留原始异常信息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="innerException"></param>
        public KnowException(HttpStatusCode httpStatus, string message, Exception innerException)
            : base(message, innerException)
        {
            HttpStatus = (int)httpStatus;
        }

        /// <summary>
        /// 已知异常，保留原始异常信息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="innerException"></param>
        public KnowException(HttpStatusCode httpStatus, Exception innerException)
            : base(string.Empty, innerException)
        {
            HttpStatus = (int)httpStatus;
        }

        /// <summary>
        /// 已知异常，保留原始异常信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public KnowException(string message, Exception innerException)
            : base(message, innerException)
        {
            HttpStatus = (int)HttpStatusCode.ExpectationFailed;
        }
    }
}
