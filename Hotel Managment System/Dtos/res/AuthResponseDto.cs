namespace Hotel_Managment_System.Dtos.res
{
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public IEnumerable<string> Errors { get; set; }
        public object Data { get; set; }
    }
}
