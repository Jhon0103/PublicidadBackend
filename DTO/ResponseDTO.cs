namespace DTO
{
    public class ResponseDTO<T>
    {
        public int status { get; set; }       // 1 = ok, 0 = error
        public string message { get; set; }   // texto útil
        public int code { get; set; }         // HTTP status code
        public T data { get; set; }           // lo que devuelvas (puede ser objeto, lista, etc.)
        public object errors { get; set; }    // validaciones, excepciones, etc.
    }
}
