using JARVIS.Shared.Enums;

namespace JARVIS.Shared.Responses
{
    /// <summary>
    /// Basic ResponseT Class
    /// </summary>
    /// <typeparam name="T"> List class</typeparam>
    public class ResponseT<T>
    {
        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Data
        /// </summary>
        public T Data { get; set; }

        public void update(StatusCodes code, string message)
        {
            this.Code = (int)code;
            this.Message = message;
        }
        public void update(StatusCodes code, string message, T data)
        {
            this.Code = (int)code;
            this.Message = message;
            this.Data = data;
        }


    }


    /// <summary>
    /// Basic ResponseList Class
    /// </summary>
    /// <typeparam name="T"> List class</typeparam>
    public class ResponseList<T>
    {
        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Data
        /// </summary>
        public List<T> Data { get; set; }

        public void update(StatusCodes code, string message)
        {
            this.Code = (int)code;
            this.Message = message;
        }
        public void update(StatusCodes code, string message, List<T> data)
        {
            this.Code = (int)code;
            this.Message = message;
            this.Data = data;
        }


    }

}
