// ATIVIDADE 1
// Console.WriteLine("Escreva o primeiro número:");
// int num1  = int.Parse(Console.ReadLine());
// Console.WriteLine("Escreva o segundo número:");
// int num2  = int.Parse(Console.ReadLine());
// int soma  = num1 + num2;
// Console.WriteLine("A soma é: " + soma);
// int subtracao = num1 - num2;
// Console.WriteLine("A subtração é: " + subtracao);
// int multiplcacao = num1* num2;
// Console.WriteLine("A multiplação desses dois números é: " + multiplcacao);
// int divisao  = num1 /num2;
// Console.WriteLine("A divisão desses dois números é: " + divisao);


// ATIVIDADE 2
// Console.WriteLine("Escreva um número para ver seu dobro e seu triplo: ");
// int numeroescolhido = int.Parse(Console.ReadLine());
// int dobro = numeroescolhido * 2;
// int triplo = numeroescolhido * 3;
// Console.WriteLine("O dobro do número escolhido é: " + dobro);
// Console.WriteLine("O triplo do número escolhido é: " + triplo);

//ATIVIDADE 3 
// Console.WriteLine("Escreva seu nome: ");
// string nome = Console.ReadLine();
// Console.WriteLine("Bom dia, " + nome + "! Seja bem vindo(a)");

//ATIVIDADE 4
// Console.WriteLine("Escreva seu nome: ");
// string nome = Console.ReadLine();
// Console.WriteLine("Escreva sua idade: ");
// int idade = int.Parse(Console.ReadLine());
// int idadfuturo = idade + 10;
// Console.WriteLine("Olá " + nome + ", daqui a 10 anos você terá " + idadfuturo + " anos.");

//ATIVIDADE 5
// Console.WriteLine("Escreva um número: ");
// int numero = int.Parse(Console.ReadLine());
// if (numero % 2 == 0)
// {
//     Console.WriteLine("O número " + numero + " é par.");
// }
// else
// {
//     Console.WriteLine("O número " + numero + " é ímpar.");
// }

//ATIVIDADE 6
// Console.WriteLine("Escreva o primeiro número: ");
// int num1 = int.Parse(Console.ReadLine());
// Console.WriteLine("Escreva o segundo número: ");
// int num2 = int.Parse(Console.ReadLine());
// if (num1 > num2)
// {
//     Console.WriteLine("O maior número é: " + num1);
// }
// else if (num2 > num1)
// {
//     Console.WriteLine("O maior número é: " + num2);
// }
// else if (num1 == num2)
// {
//     Console.WriteLine("Os números são iguais.");
// }

//ATIVIDADE 7
// Console.WriteLine("Escreva o nome do aluno: ");
// string nomealuno = Console.ReadLine();
// Console.WriteLine("Escreva a sua nota: ");
// double nota = double.Parse(Console.ReadLine());
// if (nota >= 7.0)
// {
//     Console.WriteLine ("Parabéns " + nomealuno + ", você foi aprovado(a) com a nota " + nota + "!");
// }
// else if (nota > 5.0 && nota <7.0)
// {
//     Console.WriteLine("Ola " + nomealuno + " voce está de recuperação com a nota " + nota + ".");
// }
// else
// {
//     Console.WriteLine("Infelizmente " + nomealuno + ", você foi reprovado(a) com a nota " + nota + ".");
// }   

//ATIVIDADE 8
// Console.WriteLine("Escreva o seu nome: ");
// string nome = Console.ReadLine();
// Console.WriteLine("Escreva sua idade: ");
// int idade = int.Parse(Console.ReadLine());
// if (idade < 18)
// {
//     Console.WriteLine(nome + " é menor de idade.");
// }
// else if (idade >= 18)
// {
//     Console.WriteLine(nome + " é maior de idade.");
// }

//ATIVIDADE 9
// Console.WriteLine("Escreva um número aleatório: ");
// int numero = int.Parse(Console.ReadLine());
// if (numero > 0)
// {
//     Console.WriteLine("O número " + numero + " é positivo");
// }
// else if (numero == 0)
// {
//     Console.WriteLine("O número é zero");
// }

// else if (numero < 0)
// {
//     Console.WriteLine("O número " + numero + " é negativo");
// }

// ATIVIDADE 10
// for (int numero = 1; numero <= 10; numero++)
// {
//     Console.WriteLine(numero);
// }

// ATIVIDADE 11
// for (int numero = 1; numero <= 50; numero ++)
// {
//     if (numero % 2 == 0)
//     {
//         Console.WriteLine(numero);
//     }
// }

// ATIVIDADE 12
// Console.WriteLine("Escreva um número para ver sua tabuada: ");
// int numero = int.Parse(Console.ReadLine());
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(numero + " x " + i + " = " + (numero * i));
// }

// ATIVIDADE 13
//   int soma = 0;

//         for (int numero = 1; numero != 0;)
//         {
//             Console.Write("Digite um número (0 para sair): ");
//             numero = int.Parse(Console.ReadLine());
//             soma += numero;
//         }

//         Console.WriteLine("A soma dos números é: " + soma);
    
    // ATIVIDADE 14