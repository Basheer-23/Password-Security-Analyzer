public class Pass
{
    public int Id { get; set; }

    public string PasswordHash { get; set; }

    public bool IsBreached { get; set; }

    public string Strength { get; set; }
}