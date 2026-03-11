using System;
public class Program {
    public static void Main() {
        Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("password"));
        Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("12345678"));
        Console.WriteLine(BCrypt.Net.BCrypt.Verify("12345678", "$2a$11$0B1rJ6X0mE.D.6z1V0P1J.M5SgY2V2W2J7V2J2V2W2V2V.W.V2V2V"));
    }
}
