
        Student good = new Student("Ali", "Dushanbe", "CS", 2, 1500.0);
        Console.WriteLine(good.ToString());
        good.SetProgram("IT");
        Console.WriteLine("Program after update: " + good.GetProgram());
        Console.WriteLine(good.ToString());
        Staff nice = new Staff("Bob", "Khujand", "SchoolA", 2000.0);
        Console.WriteLine(nice.ToString());
        nice.SetPay(2500);
        Console.WriteLine("Pay after update: " + nice.GetPay());
        Console.WriteLine(nice.ToString());
    
