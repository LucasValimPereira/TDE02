Console.WriteLine("Digite o primerio número: ");
double numeroUm = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Digite o segundo número: ");
double numeroDois = Convert.ToDouble(Console.ReadLine());

double soma = numeroUm + numeroDois;
double subtracao = numeroUm - numeroDois;
double multiplicacao = numeroUm * numeroDois;
double divisao = numeroUm / numeroDois;

string resultConcatenado = "A soma é = " + soma + "?";
string resultInterpolado = $"A sulbtração é = {subtracao} ";
string resultInterpolaçao = $"A multiplição é = {multiplicacao}";
//plcaholders
string resultPlaceholder = String.Format("A divisão é igual = {0}", divisao);
//quebrar linha \n
string resultPlaceholders = String.Format("A soma é = {0}\n A subtração é = {1}", soma, subtracao);

Console.WriteLine(resultConcatenado);
Console.WriteLine(resultInterpolado);
Console.WriteLine(resultInterpolaçao);
Console.WriteLine(resultPlaceholder);
Console.WriteLine(resultPlaceholders);