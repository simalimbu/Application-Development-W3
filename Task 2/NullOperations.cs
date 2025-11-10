using System;

namespace Task_2;

public class NullOperations
{

    public void PerformNullChecks()
    {
        // Step 1: Declare a string variable named username and assign null to it
        string username = null;

        // Step 2: Use Ternary Operator (? :) to check whether username is null
        string message = (username == null) ? "Username is not available" : username;
        Console.WriteLine(message);

        // Step 3: Perform the same null checking using the Null-Coalescing Operator (??)
        Console.WriteLine(username ?? "Username is not available (using ?? operator)");

        // Step 4: Use the Null-Coalescing Assignment Operator (??=)
        username ??= "DefaultUser";
        Console.WriteLine("Updated username: " + username);
    }

}
