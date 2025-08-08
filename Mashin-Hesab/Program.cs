using mohasebe;

hesab calc=new hesab();
calc.Size = 2;
calc.Color = hesab.colorenum.black;
calc.Price = 1300;
calc.IsBattery = true;
calc.IsForStudent = true;

double numone = 0;
double numtwo = 0;

Console.Write("how num1?");
numone=Convert.ToDouble(Console.ReadLine());

Console.Write("how num2?");
numtwo = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("how operator(*,/,+,-)?");
string operation = Console.ReadLine();

double? result = null;

switch(operation)
{
    case "*":
        result=calc.Multiplication(numone, numtwo); break;
    case "/":
        result = calc.Division(numone, numtwo); break;
    case "+":
        result = calc.Addition(numone, numtwo); break;
    case "-":
        result = calc.Subtraction(numone, numtwo); break;
}
if(result!=null)
{
    Console.WriteLine("result=  " + result);
}    
Console.ReadKey();

