//Q1

/* first proplem is the fields are public so any one can put invalid data
second proplem is that no validation in balance so it can be negative value
/*Fix by 
Private string owner;
private doble Balance;
validation
if (amount <= 0)
    throw new ArgumentException("Invalid amount");

if (amount > balance)
    throw new InvalidOperationException("Insufficient funds");
c) it could cause invalid data and not helping in future modification
}

/* Q2 : field : variables declared inside the class
property : control access to field setter and getter 
yes it can contain logic : like  validation
set {
if (balance < 0)
throw new InvalidOperationException

}

*/

class Age
{
    private int dateOfBirth = 2000;

    public int AgeCalculation
    {
        get
        {
            return DateTime.Now.Year - dateOfBirth;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        var age = new Age();
        Console.WriteLine(age.AgeCalculation);
    }
}